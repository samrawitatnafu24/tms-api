using System.Collections.Generic;

namespace TmsApi.Dtos; // Fixed namespace

public class CourseDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int EnrollmentCount { get; set; }
    public int MaxCapacity { get; set; }
    public List<LinkDto> Links { get; set; } = new();
}
