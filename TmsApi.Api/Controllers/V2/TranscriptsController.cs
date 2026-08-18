using System.Threading.Channels;
using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TmsApi.Application.Transcripts;
using TmsApi.Infrastructure.Transcripts;

namespace TmsApi.Api.Controllers.V2;

[ApiController]
[Route("api/v{version:apiVersion}/transcripts")]
[ApiVersion("2.0")]
[ApiExplorerSettings(GroupName = "v2")]
public class TranscriptsController(
    Channel<TranscriptRequest> channel,
    ITranscriptStatusStore statusStore) : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting("transcripts")]
    public async Task<IActionResult> RequestTranscript(
        [FromBody] TranscriptRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            var existingReportId = await statusStore.GetReportIdForIdempotencyKeyAsync(idempotencyKey, ct);
            if (existingReportId is not null)
            {
                var existingStatus = await statusStore.GetAsync(existingReportId, ct);
                return Accepted(
                    Url.Action(nameof(GetStatus), new { version = "2.0", id = existingReportId }),
                    existingStatus);
            }
        }

        var reportId = Guid.NewGuid().ToString("N")[..12];
        var status = await statusStore.CreateAsync(reportId, request.StudentId, ct);

        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            await statusStore.LinkIdempotencyKeyAsync(idempotencyKey, reportId, ct);
        }

        await channel.Writer.WriteAsync(request.WithReportId(reportId), ct);

        Response.Headers.RetryAfter = "5";

        return Accepted(
            Url.Action(nameof(GetStatus), new { version = "2.0", id = reportId }),
            status);
    }

    [HttpGet("{id}/status")]
    public async Task<IActionResult> GetStatus(string id, CancellationToken ct)
    {
        var status = await statusStore.GetAsync(id, ct);

        return status is null
            ? NotFound(new ProblemDetails
            {
                Title = "Transcript not found",
                Detail = $"No transcript request with id '{id}'.",
                Status = StatusCodes.Status404NotFound
            })
            : Ok(status);
    }

    // Bypasses controller route nesting with standard root layout path mapping
    [HttpGet("~/api/v2/transcripts-download/{id}")]
    public IActionResult DownloadTranscript(string id)
    {
        var fileContent = System.Text.Encoding.UTF8.GetBytes(
            $"--- OFFICIAL STUDENT TRANSCRIPT RECORD ---\n" +
            $"Report Tracking Identifier: {id}\n" +
            $"Verification Date: {DateTimeOffset.UtcNow:F}");

        return File(
            fileContent,
            "text/plain",
            $"transcript_{id}.txt"
        );
    }
}
