using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;
using TmsApi.Application.Enrollments.Commands;

namespace TmsApi.Tests;

public class EnrollmentPipelineTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private const string BaseRoute = "/api/v1/enrollments";

    public EnrollmentPipelineTests(CustomWebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_Enrollments_Returns200OkAndValidJsonArray()
    {
        // Act - Requesting data using the correct API versioning route prefix
        var response = await _client.GetAsync(BaseRoute);

        // Assert - Verify HTTP status contract maps cleanly to 200 OK
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Assert - Verify JSON structural shape maps to a raw array based on your endpoint logic
        var content = await response.Content.ReadAsStringAsync();
        using var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        Assert.Equal(JsonValueKind.Array, root.ValueKind);
    }

    [Fact]
    public async Task Post_Enrollment_WithInvalidPayload_ReturnsValidationFailureStatusCode()
    {
        // Arrange - Triggers validation logic using a dummy courseId variable (e.g., 999)
        // Your controller expects a request body object (EnrollStudentRequest)
        var invalidRequestPayload = new { StudentId = 0 };

        // Act - Appending route parameters matching: [HttpPost("courses/{courseId:int}")]
        var response = await _client.PostAsJsonAsync($"{BaseRoute}/courses/999", invalidRequestPayload);

        // Assert - Verify validation framework intercepts correctly (400 or 404 if parent course missing)
        // Since we are validating an invalid payload (StudentId: 0), it returns BadRequest/ValidationProblem Details
        Assert.True(
            response.StatusCode == HttpStatusCode.BadRequest ||
            response.StatusCode == HttpStatusCode.UnprocessableEntity ||
            response.StatusCode == HttpStatusCode.NotFound,
            $"Expected Validation Failure or NotFound intercept, but route returned: {response.StatusCode}."
        );
    }
}
