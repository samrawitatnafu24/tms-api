using FluentValidation; 
using Microsoft.AspNetCore.Diagnostics; 
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace TmsApi.Api.ExceptionHandlers; 
 
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler 
{ 
    public async ValueTask<bool> TryHandleAsync( 
        HttpContext httpContext, Exception exception, CancellationToken ct) 
    { 
        // 1. Group incoming exceptions into distinct status mappings via pattern matching
        var (status, title, detail, errors) = exception switch 
        { 
            ValidationException ve => ( 
                StatusCodes.Status400BadRequest, 
                "Validation failed", 
                "One or more fields are invalid. See errors for details.", 
                (IDictionary<string, string[]>?)ve.Errors 
                    .GroupBy(e => e.PropertyName) 
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())), 
            _ => ( 
                StatusCodes.Status500InternalServerError, 
                "Server error", 
                $"An unexpected error occurred. Trace ID: {httpContext.TraceIdentifier}", 
                null) 
        }; 
 
        // 2. Safely log internal 500 errors with diagnostic context tokens
        if (status == StatusCodes.Status500InternalServerError) 
        {
            logger.LogError(exception, "Unhandled exception (trace={TraceId})", httpContext.TraceIdentifier); 
        }
 
        // 3. Construct standard RFC 7807 compliant ProblemDetails layout
        var problem = new ProblemDetails 
        { 
            Status = status, 
            Title = title, 
            Detail = detail, 
            Instance = httpContext.Request.Path 
        }; 
        
        // 4. Inject structured client dictionary context if available
        if (errors is not null) 
        {
            problem.Extensions["errors"] = errors; 
        }
        
        // 5. Commit payload directly to the network pipe
        httpContext.Response.StatusCode = status; 
        httpContext.Response.ContentType = "application/problem+json"; 
        
        await httpContext.Response.WriteAsJsonAsync(problem, ct); 
        return true; 
    } 
}
