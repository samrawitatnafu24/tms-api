using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TmsApi.Dtos; // Ensures your DTO paths match the project's namespace
using TmsApi.Data.Services;

namespace TmsApi.Controllers;

[ApiController]
[Route("api/courses")]
[Tags("Courses")]
[Produces("application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class CoursesController(
    ICourseService courseService,
    LinkGenerator linkGenerator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<CourseResponseDto>), StatusCodes.Status200OK)]
    [EndpointSummary("List courses with pagination")]
    [EndpointDescription("Returns a paginated, optionally filtered list of TMS courses. PageSize is capped at 50.")]
    public async Task<IActionResult> GetCourses([FromQuery] PagedRequest request, CancellationToken ct)
    {
        var result = await courseService.GetCoursesAsync(request, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}", Name = nameof(GetCourseById))]
    [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("Get a course by ID")]
    [EndpointDescription("Returns course details with HATEOAS links. Returns 404 if the course does not exist.")]
    public async Task<IActionResult> GetCourseById(int id, CancellationToken ct)
    {
        var course = await courseService.GetByIdAsync(id, ct);
        if (course is null) 
        {
            return NotFound();
        }

        // Generate dynamic paths safely using stable route names
        string? selfPath = linkGenerator.GetPathByName(HttpContext, nameof(GetCourseById), new { id });
        string? updatePath = linkGenerator.GetPathByName(HttpContext, nameof(GetCourseById), new { id }); 
        string? deletePath = linkGenerator.GetPathByName(HttpContext, nameof(GetCourseById), new { id }); 
        string? enrollmentsPath = linkGenerator.GetPathByName(HttpContext, "ListCourseEnrollments", new { courseId = id });

        // Lab Safety assertion check against null values
        if (selfPath is null || updatePath is null || deletePath is null || enrollmentsPath is null)
        {
            throw new InvalidOperationException("HATEOAS generation layout failed. Confirm route names exist.");
        }

        // Build the core navigation payload array
        var links = new List<LinkDto>
        {
            new(rel: "self", href: selfPath, method: "GET"),
            new(rel: "update", href: updatePath, method: "PUT"),
            new(rel: "delete", href: deletePath, method: "DELETE"),
            new(rel: "enrollments", href: enrollmentsPath, method: "GET")
        };

        // Business rule evaluation: check course remaining capacity limits
        if (course.EnrollmentCount < course.MaxCapacity)
        {
            links.Add(new(rel: "enroll", href: enrollmentsPath, method: "POST"));
        }

        // Map values into the final self-describing output contract
        var detailDto = new CourseDetailDto
        {
            Id = course.Id,
            Title = course.Title,
            Code = course.Code,
            EnrollmentCount = course.EnrollmentCount,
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
        var createdCourse = await courseService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetCourseById), new { id = createdCourse.Id }, createdCourse);
    }
}
