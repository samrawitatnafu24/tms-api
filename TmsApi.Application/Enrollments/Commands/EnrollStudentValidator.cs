using FluentValidation;

namespace TmsApi.Application.Enrollments.Commands;

public class EnrollStudentValidator : AbstractValidator<EnrollStudentCommand>
{
    public EnrollStudentValidator()
    {
        // 1. Validate primitive business constraints
        RuleFor(x => x.StudentId)
            .GreaterThan(0)
            .WithMessage("Student ID must be a positive number.");

        // 2. Structural presence constraint
        RuleFor(x => x.CourseCode)
            .NotEmpty()
            .WithMessage("Course code is required.");

        // 3. Strict contractual pattern matching
        RuleFor(x => x.CourseCode)
            .Matches(@"^[A-Z]{3}-\d{3}$")
            .WithMessage("Course code must follow the format XXX-000 (e.g., CSE-101).");
    }
}
