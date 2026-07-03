using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using TmsApi.Entities;
using TmsApi.Data;
using TmsApi;
using TmsApi.Persistence; // Points to your DataSeeder namespace
using Scalar.AspNetCore; 

var builder = WebApplication.CreateBuilder(args);

// Configure database contexts and raw query logging
builder.Services.AddDbContext<TmsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TmsDatabase"))
        .LogTo(Console.WriteLine, LogLevel.Information) 
        .EnableSensitiveDataLogging());                

// =========================================================================
// MODULE 6 SESSION 2: GLOBAL ACTION FILTER INTEGRATION
// =========================================================================
// Registered globally so that cross-cutting logger tracking is automatically executed
builder.Services.AddControllers(options =>
{
    options.Filters.Add<TmsApi.Filters.AuditLogFilter>();
});

// Module 6 Required: Validation and Business Rule Error handling services
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

// Register framework fallback authentication constraints
builder.Services.AddAuthentication("Training")
    .AddScheme<AuthenticationSchemeOptions, TrainingAuthHandler>("Training", null);
builder.Services.AddAuthorization();

// =========================================================================
// 1. SERVICE REGISTRATION (Fully Qualified Explicit Paths)
// =========================================================================
builder.Services.AddScoped<TmsApi.Data.Services.ICourseService, TmsApi.Data.Services.CourseService>();
builder.Services.AddScoped<TmsApi.Data.Services.IEnrollmentService, TmsApi.Data.Services.EnrollmentService>();

var app = builder.Build();

// =========================================================================
// 2. MIDDLEWARE PIPELINE CONFIGURATION (Ordering Matters Explicitly!)
// =========================================================================
app.UseMiddleware<RequestLoggingMiddleware>();

// Module 6 Required: Intercepts unhandled exceptions and converts them to clean ProblemDetails JSON
app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseHttpsRedirection();
app.UseRouting();

// Security MUST intercept requests right after routing matches them, and ALWAYS before endpoints run
app.UseAuthentication();
app.UseAuthorization();

// =========================================================================
// 3. ENDPOINT DEFINITIONS
// =========================================================================
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

// Anonymous test endpoint to instantly verify the API is listening without authorization blockers
app.MapGet("/api/test", () => Results.Ok("API configuration is working perfectly!"));

// Secured testing verification placeholder endpoint for Session 1 evaluation
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101",
    studentId = "S-001",
    letterGrade = "A"
}))
.RequireAuthorization(); 

// =========================================================================
// AUTOMATED DATABASE SEED OPERATION LAYER AT SYSTEM STARTUP
// =========================================================================
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TmsDbContext>();
    
    // Applies any pending schema migrations and guarantees database instance state existence
    context.Database.Migrate(); 

    // Baseline fallback seeding for initialization safety
    if (!context.Students.Any())
    {
        var students = new List<Student>
        {
            new() { RegistrationNumber = "TMS-2026-0001", Name = "Alice Smith", GPA = 3.8m, IsActive = true },
            new() { RegistrationNumber = "TMS-2026-0002", Name = "Bob Jones", GPA = 2.9m, IsActive = true },
            new() { RegistrationNumber = "TMS-2026-0003", Name = "Charlie Brown", GPA = 3.4m, IsActive = false },
            new() { RegistrationNumber = "TMS-2026-0004", Name = "Diana Prince", GPA = 3.9m, IsActive = true },
            new() { RegistrationNumber = "TMS-2026-0005", Name = "Evan Wright", GPA = 2.5m, IsActive = true }
        };
        context.Students.AddRange(students);
        context.SaveChanges();
    }
}

// Module 6 Session 2 Requirement: Run the deterministic 25 courses seeder only in Development
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<TmsDbContext>();
    // Invokes the scalable 25 courses data loader asynchronously safely
    await DataSeeder.SeedAsync(context);
}

app.Run();
