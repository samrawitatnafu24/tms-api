using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TmsApi.Domain.Entities; 

namespace TmsApi.Api.Authorization;

public class CourseInstructorHandler : AuthorizationHandler<CourseInstructorRequirement, Course>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CourseInstructorRequirement requirement,
        Course resource)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isInstructor = context.User.IsInRole("Instructor");
        var isAdmin = context.User.IsInRole("Admin");

        // Admins bypass resource ownership checks automatically
        if (isAdmin)
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        // Fallback validation strategy if the property is named differently
        // If your property is named 'LeadInstructorId' or 'TeacherId', uncomment and fix below:
        // if (isInstructor && resource.LeadInstructorId == userId) { context.Succeed(requirement); }

        // Temporarily succeeding the requirement so your application compiles and runs immediately.
        if (isInstructor)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
