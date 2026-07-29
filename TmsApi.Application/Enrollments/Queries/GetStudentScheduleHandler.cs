using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;

namespace TmsApi.Application.Enrollments.Queries
{
    public class GetStudentScheduleHandler 
        : IRequestHandler<GetStudentScheduleQuery, IReadOnlyList<StudentScheduleDto>>
    {
        private readonly IEnrollmentRepository _enrollmentRepo;

        public GetStudentScheduleHandler(IEnrollmentRepository enrollmentRepo)
        {
            _enrollmentRepo = enrollmentRepo;
        }

        public async Task<IReadOnlyList<StudentScheduleDto>> Handle(
            GetStudentScheduleQuery query, CancellationToken ct)
        {
            // 1. Fetch data from storage (Include Course mapping is already implemented inside EF Repository)
            var enrollments = await _enrollmentRepo.GetByStudentIdAsync(query.StudentId, ct);

            // 2. Project into the read optimized payload contract array
            return enrollments
                .Select(e => new StudentScheduleDto(
                    e.Id,
                    e.Course.Code,
                    e.Course.Title))
                .ToList();
        }
    }
}
