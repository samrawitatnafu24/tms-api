using System.Collections.Generic;

namespace TmsApi.Domain.Entities;
public class Course
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    
    // Ensure this property name is written exactly as MaxCapacity
    public int MaxCapacity { get; set; }
    
    public bool IsArchived { get; set; } 

    // Navigation Properties
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
    public ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
}
