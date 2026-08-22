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
[Route("api/v1/enrollments")]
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

    // GET: api/v1/enrollments
    // LAB 2 ACTION: Used by Angular Instructor Dashboard store hook to load global metrics
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EnrollmentResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllEnrollments(CancellationToken ct)
    {
        var enrollments = await _context.Enrollments
            .AsNoTracking()
            .Select(e => new EnrollmentResponseDto(e.Id, e.CourseId, e.StudentId, e.EnrolledAt))
            .ToListAsync(ct);

        return Ok(enrollments);
    }

    // POST: api/v1/enrollments/{id}/approve
    // LAB 2 ACTION: Invoked by Angular store action method triggers to update state metrics
    [HttpPost("{id}/approve")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ApproveEnrollment(int id)
    {
        await _hubContext.Clients.All.ReceiveEnrollmentStatusUpdated(id.ToString(), "Approved");
        return Ok();
    }

    // GET: api/v1/enrollments/courses/{courseId}
    // RETRO COMPATIBILITY: Legacy specific course lookup routing
    [HttpGet("courses/{courseId:int}")]
    [ProducesResponseType(typeof(IReadOnlyList<EnrollmentResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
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

    // GET: api/v1/enrollments/courses/{courseId}/{id}
    [HttpGet("courses/{courseId:int}/{id:int}", Name = nameof(GetEnrollment))]
    [ProducesResponseType(typeof(EnrollmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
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

    // POST: api/v1/enrollments/courses/{courseId}
    [HttpPost("courses/{courseId:int}")]
    [ProducesResponseType(typeof(EnrollmentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EnrollStudent(int courseId, [FromBody] EnrollStudentRequest request, CancellationToken ct)
    {
        var courseMaxCapacity = await _context.Courses
            .AsNoTracking()
            .Where(c => c.Id == courseId)
            .Select(c => (int?)c.MaxCapacity)
            .FirstOrDefaultAsync(ct);

        if (courseMaxCapacity is null)
        {
            return NotFound(new ProblemDetails { Detail = $"Parent Course {courseId} not found." });
        }

        var currentEnrollmentCount = await _context.Enrollments
            .CountAsync(e => e.CourseId == courseId, ct);

        if (currentEnrollmentCount >= courseMaxCapacity.Value)
        {
            return Conflict(new ProblemDetails { Detail = "Course capacity has been fully reached." });
        }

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
