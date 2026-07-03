using System.Threading;
using System.Threading.Tasks;
using TmsApi.DTOs;

namespace TmsApi.Data.Services;

public interface IEnrollmentServices
{
    Task<EnrollmentResponseDto?> GetByIdAsync(int courseId, int id, CancellationToken ct);
    Task<EnrollmentResponseDto> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct);
}
