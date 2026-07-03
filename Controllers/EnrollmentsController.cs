using System.Threading;
using System.Threading.Tasks;
using TmsApi.Dtos; // This line is what fixes the missing DTO errors
using TmsApi.DTOs;
namespace TmsApi.Data.Services;

public interface IEnrollmentService
{
    Task<EnrollmentResponseDto?> GetByIdAsync(int courseId, int id, CancellationToken ct);
    Task<EnrollmentResponseDto> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct);
}
