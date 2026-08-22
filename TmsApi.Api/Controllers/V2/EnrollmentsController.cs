using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Domain.Entities;
using TmsApi.Application.DTOs;
using Microsoft.AspNetCore.SignalR; 
using TmsApi.Application.Hubs;        
using TmsApi.Api.Hubs;               

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/courses/{courseId:int}/enrollments")]
[Tags("Enrollments")]
[Produces("application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class EnrollmentsController : ControllerBase 
{
    private readonly TmsDbContext _context;
    private readonly IHubContext<TmsHub, ITmsHubClient> _hubContext; 

   
    public EnrollmentsController(TmsDbContext context, IHubContext<TmsHub, ITmsHubClient> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    [HttpGet(Name = "ListCourseEnrollments")]
    [ProducesResponseType(typeof(IReadOnlyList<EnrollmentResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("List enrolments for a course")]
    public async Task<IActionResult> GetEnrollments(int courseId, CancellationToken ct)
    {
        var courseExists = await _context.Courses.AnyAsync(c => c.Id == courseId, ct);
        if (!courseExists) 
        {
            return NotFound(new ProblemDetails { Detail = $"Course {courseId} not found." });
        }

        var enrollments = await _context.Enrollments
            .AsNoTracking()
            .Where(e => e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(e.Id, e.CourseId, e.StudentId, e.EnrolledAt))
            .ToListAsync(ct);

        return Ok(enrollments);
    }

    [HttpGet("{id:int}", Name = nameof(GetEnrollment))]
    [ProducesResponseType(typeof(EnrollmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [EndpointSummary("Get one enrolment for a course")]
    public async Task<IActionResult> GetEnrollment(int courseId, int id, CancellationToken ct)
    {
        var enrollment = await _context.Enrollments
            .AsNoTracking()
            .Where(e => e.Id == id && e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(e.Id, e.CourseId, e.StudentId, e.EnrolledAt))
            .FirstOrDefaultAsync(ct);

        if (enrollment is null) 
        {
            return NotFound(new ProblemDetails { Detail = $"Enrollment {id} not found." });
        }

        return Ok(enrollment);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EnrollmentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [EndpointSummary("Enrol a student in a course")]
    [EndpointDescription("Returns 404 if the course does not exist, 409 if the course has reached MaxCapacity.")]
    public async Task<IActionResult> EnrollStudent(int courseId, [FromBody] EnrollStudentRequest request, CancellationToken ct)
    {
        // 1. Fetch the course to verify it exists and get its maximum capacity limit
        var courseMaxCapacity = await _context.Courses
            .AsNoTracking()
            .Where(c => c.Id == courseId)
            .Select(c => (int?)c.MaxCapacity)
            .FirstOrDefaultAsync(ct);

        if (courseMaxCapacity is null) 
        {
            return NotFound(new ProblemDetails { Detail = $"Parent Course {courseId} not found." });
        }

        // 2. Count active entries dynamically from the related database table
        var currentEnrollmentCount = await _context.Enrollments
            .CountAsync(e => e.CourseId == courseId, ct);

        // 3. Enforce the production capacity verification constraint rule
        if (currentEnrollmentCount >= courseMaxCapacity.Value)
        {
            return Conflict(new ProblemDetails { Detail = "Course capacity has been fully reached." });
        }

        // 4. Save the student record registration entry safely
        var enrollment = new Enrollment
        {
            CourseId = courseId,
            StudentId = request.StudentId,
            EnrolledAt = DateTime.UtcNow
        };

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync(ct);
        
        var resultDto = new EnrollmentResponseDto(enrollment.Id, enrollment.CourseId, enrollment.StudentId, enrollment.EnrolledAt);

       
        await _hubContext.Clients.All.ReceiveEnrollmentStatusUpdated(enrollment.Id.ToString(), "Approved");

        return CreatedAtAction(nameof(GetEnrollment), new { courseId, id = resultDto.Id }, resultDto);
    }
}
