using MediatR;
using System.Collections.Generic;

namespace TmsApi.Application.Enrollments.Queries;
public record GetStudentScheduleQuery(int StudentId) : IRequest<IReadOnlyList<StudentScheduleDto>>;
public record StudentScheduleDto(int EnrollmentId, string CourseCode, string CourseTitle);
