using Xunit;
using TmsApi.Application.Grading;

namespace TmsApi.Tests;

public class GradingServiceTests
{
    private readonly GradingService _sut;

    public GradingServiceTests()
    {
        _sut = new GradingService();
    }

    [Theory]
    [InlineData(75, 100, GradeLevel.Distinction)]
    [InlineData(70, 100, GradeLevel.Distinction)] // Exact boundary
    [InlineData(69.9, 100, GradeLevel.Pass)]      // Just below distinction
    [InlineData(50, 100, GradeLevel.Pass)]        // Exact boundary
    [InlineData(49.9, 100, GradeLevel.Fail)]      // Just below pass
    [InlineData(0, 100, GradeLevel.Fail)]         // Zero boundary
    public void CalculateLetterGrade_ValidInputs_ReturnsExpectedGradeLevel(decimal score, decimal maxScore, GradeLevel expected)
    {
        // Act
        var result = _sut.CalculateLetterGrade(score, maxScore);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(-1, 100)]   // Negative score
    [InlineData(105, 100)]  // Score exceeding MaxScore
    [InlineData(50, 0)]     // Zero MaxScore
    [InlineData(50, -10)]   // Negative MaxScore
    public void CalculateLetterGrade_InvalidInputs_ReturnsInvalid(decimal score, decimal maxScore)
    {
        // Act
        var result = _sut.CalculateLetterGrade(score, maxScore);

        // Assert
        Assert.Equal(GradeLevel.Invalid, result);
    }

    [Fact]
    public void CalculateFromEnrollmentGrade_NullValue_ReturnsInvalid()
    {
        // Act
        var result = _sut.CalculateFromEnrollmentGrade(null);

        // Assert
        Assert.Equal(GradeLevel.Invalid, result);
    }
}
