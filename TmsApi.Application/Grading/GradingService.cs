namespace TmsApi.Application.Grading;

public class GradingService
{
    public const decimal DistinctionThreshold = 70m;
    public const decimal PassThreshold = 50m;

    /// <summary>
    /// Pure mapping: evaluates an achieved score against a maximum potential score.
    /// </summary>
    public GradeLevel CalculateLetterGrade(decimal score, decimal maxScore)
    {
        if (maxScore <= 0m || score < 0m || score > maxScore)
        {
            return GradeLevel.Invalid;
        }

        var pct = (score / maxScore) * 100m;

        if (pct >= DistinctionThreshold) return GradeLevel.Distinction;
        if (pct >= PassThreshold) return GradeLevel.Pass;

        return GradeLevel.Fail;
    }

    /// <summary>
    /// Single-decimal path: maps an existing nullable Enrollment.Grade percentage out of 100m.
    /// </summary>
    public GradeLevel CalculateFromEnrollmentGrade(decimal? enrollmentGradePercent)
    {
        if (enrollmentGradePercent is null)
        {
            return GradeLevel.Invalid;
        }

        return CalculateLetterGrade(enrollmentGradePercent.Value, maxScore: 100m);
    }
}
