using System.Threading.Tasks;

namespace TmsApi.Application.Hubs
{
    public interface ITmsHubClient
    {
        
        Task ReceiveTranscriptReady(string studentId, string status);
        
        Task ReceiveCourseUpdate(string courseCode, int enrollmentCount);
        Task ReceiveGradePosted(string studentId, string courseCode, decimal score);
        Task ReceiveEnrollmentStatusUpdated(string enrollmentId, string status);
    }
}
