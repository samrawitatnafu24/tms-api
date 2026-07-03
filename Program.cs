using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using TmsApi.Entities;
using TmsApi.Data;
using TmsApi;

var builder = WebApplication.CreateBuilder(args);

// Configure database contexts and raw query logging
builder.Services.AddDbContext<TmsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TmsDatabase"))
        .LogTo(Console.WriteLine, LogLevel.Information) 
        .EnableSensitiveDataLogging());                

builder.Services.AddControllers();

// Register framework fallback authentication constraints
builder.Services.AddAuthentication("Training")
    .AddScheme<AuthenticationSchemeOptions, TrainingAuthHandler>("Training", null);
builder.Services.AddAuthorization();

// =========================================================================
// 1. SERVICE REGISTRATION (Fully Qualified Explicit Paths)
// =========================================================================
// Register application service layer dependencies explicitly via the working Data.Services path
builder.Services.AddScoped<TmsApi.Data.Services.ICourseService, TmsApi.Data.Services.CourseService>();
builder.Services.AddScoped<TmsApi.Data.Services.IEnrollmentService, TmsApi.Data.Services.EnrollmentService>();


var app = builder.Build();

// =========================================================================
// 2. MIDDLEWARE PIPELINE CONFIGURATION (Ordering Matters Explicitly!)
// =========================================================================
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseExceptionHandler("/error"); 
app.UseHttpsRedirection();

app.UseRouting();

// Security MUST intercept requests right after routing matches them, 
// and ALWAYS before endpoints run!
app.UseAuthentication();
app.UseAuthorization();

// =========================================================================
// 3. ENDPOINT DEFINITIONS
// =========================================================================
app.MapControllers();

// Secured testing verification placeholder endpoint for Session 1 evaluation
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101",
    studentId = "S-001",
    letterGrade = "A"
}))
.RequireAuthorization(); 

// Automated seed test data operation layer at system startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TmsDbContext>();
    
    // Applies any pending schema migrations and guarantees database instance state existence
    context.Database.Migrate(); 

    // Check if the system repository requires initial seed data records
    if (!context.Students.Any())
    {
        // 1. Define the collection of Student baseline records
        var students = new List<Student>
        {
            new() { RegistrationNumber = "TMS-2026-0001", Name = "Alice Smith", GPA = 3.8m, IsActive = true },
            new() { RegistrationNumber = "TMS-2026-0002", Name = "Bob Jones", GPA = 2.9m, IsActive = true },
            new() { RegistrationNumber = "TMS-2026-0003", Name = "Charlie Brown", GPA = 3.4m, IsActive = false },
            new() { RegistrationNumber = "TMS-2026-0004", Name = "Diana Prince", GPA = 3.9m, IsActive = true },
            new() { RegistrationNumber = "TMS-2026-0005", Name = "Evan Wright", GPA = 2.5m, IsActive = true }
        };
        context.Students.AddRange(students);

        // 2. Define the collection of Course validation models mapped to MaxCapacity 
        var courses = new List<Course>
        {
            new Course { Code = "CSE-101", Title = "Introduction to Computer Science", MaxCapacity = 50 },
            new Course { Code = "MAT-201", Title = "Advanced Calculus", MaxCapacity = 40 },
            new Course { Code = "ENG-102", Title = "Technical Writing", MaxCapacity = 30 }
        };
        context.Courses.AddRange(courses);
        
        // Save first to push rows to PostgreSQL and populate the database-generated Identity IDs
        context.SaveChanges(); 

        // 3. Define the collection of Enrollment linkages using the newly synchronized ID tracking slots
        var enrollments = new List<Enrollment>
        {
            new() { StudentId = students[0].Id, CourseId = courses[0].Id, Grade = 4.0m },
            new() { StudentId = students[0].Id, CourseId = courses[1].Id, Grade = 3.6m },
            new() { StudentId = students[1].Id, CourseId = courses[0].Id, Grade = 2.8m },
            new() { StudentId = students[3].Id, CourseId = courses[1].Id, Grade = 3.9m }
        };
        context.Enrollments.AddRange(enrollments);
        
        // Final structural commit save to link relationships perfectly
        context.SaveChanges();
    }
}

app.Run();
