using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TmsApi.Dtos; 
using TmsApi.Infrastructure.Persistence;
using TmsApi.Domain.Entities;

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/courses")]
[Tags("Courses")]
[Produces("application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class CoursesController(TmsDbContext context) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<CourseResponseDto>), StatusCodes.Status200OK)]
    [EndpointSummary("List courses with pagination")]
    [EndpointDescription("Returns a paginated, optionally filtered list of TMS courses. PageSize is capped at 50.")]
    public async Task<IActionResult> GetCourses([FromQuery] PagedRequest request, CancellationToken ct)
    {
        var query = context.Courses.AsNoTracking();
        var totalCount = await query.CountAsync(ct);
        
        // Safety check to ensure the page index is valid for calculation
        int currentPage = request.Page < 1 ? 1 : request.Page;

        // Fixed indexing calculations by removing '??' operator conflicts
        var items = await query
            .Skip((currentPage - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new CourseResponseDto(c.Id, c.Title, c.Code, 0, c.MaxCapacity))
            .ToListAsync(ct);

        // Map directly to your clean Session 2 model parameters
        var pagedResult = new PagedResponse<CourseResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = currentPage,
            PageSize = request.PageSize
        };

        return Ok(pagedResult);
    }

    [HttpGet("{id:int}", Name = nameof(GetCourseById))]
    [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("Get a course by ID")]
    [EndpointDescription("Returns course details with HATEOAS links. Returns 404 if the course does not exist.")]
    public async Task<IActionResult> GetCourseById(int id, CancellationToken ct)
    {
        var course = await context.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (course is null) 
        {
            return NotFound();
        }

        var currentEnrollmentCount = await context.Enrollments.CountAsync(e => e.CourseId == id, ct);

        string selfPath = $"/api/courses/{id}";
        string updatePath = $"/api/courses/{id}";
        string deletePath = $"/api/courses/{id}";
        string enrollmentsPath = $"/api/courses/{id}/enrollments";

        var links = new List<LinkDto>
        {
            new(rel: "self", href: selfPath, method: "GET"),
            new(rel: "update", href: updatePath, method: "PUT"),
            new(rel: "delete", href: deletePath, method: "DELETE"),
            new(rel: "enrollments", href: enrollmentsPath, method: "GET")
        };

        if (currentEnrollmentCount < course.MaxCapacity)
        {
            links.Add(new(rel: "enroll", href: enrollmentsPath, method: "POST"));
        }

        var detailDto = new CourseDetailDto
        {
            Id = course.Id,
            Title = course.Title,
            Code = course.Code,
            EnrollmentCount = currentEnrollmentCount,
            MaxCapacity = course.MaxCapacity,
            Links = links
        };

        return Ok(detailDto);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CourseResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [EndpointSummary("Create a new course")]
    [EndpointDescription("Creates a course with a unique code. Returns 409 if the course code already exists.")]
    public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request, CancellationToken ct)
    {
        var exists = await context.Courses.AnyAsync(c => c.Code == request.Code, ct);
        if (exists) return Conflict(new ProblemDetails { Detail = "Course code already exists." });

        var course = new Course
        {
            Title = request.Title,
            Code = request.Code,
            MaxCapacity = request.MaxCapacity
        };

        context.Courses.Add(course);
        await context.SaveChangesAsync(ct);

        var responseDto = new CourseResponseDto(course.Id, course.Title, course.Code, 0, course.MaxCapacity);
        return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, responseDto);
    }
}
