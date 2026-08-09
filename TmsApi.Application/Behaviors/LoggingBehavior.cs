using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;

namespace TmsApi.Application.Behaviors;

public class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        var requestName = typeof(TRequest).Name;

        // 1. Resolve W3C TraceId context or generate an isolated correlation string
        var correlationId = Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString("N");
        var stopwatch = Stopwatch.StartNew();

        // 2. Inject structural metadata into the logging block context
        using var scope = logger.BeginScope(new Dictionary<string, object>
        {
            ["RequestName"] = requestName,
            ["CorrelationId"] = correlationId
        });

        logger.LogInformation("Handling {RequestName} (cid={CorrelationId})", requestName, correlationId);

        try
        {
            // 3. Hand execution off down the pipeline chain
            var response = await next();
            stopwatch.Stop();

            logger.LogInformation(
                "Handled {RequestName} in {ElapsedMs}ms (cid={CorrelationId})",
                requestName, stopwatch.ElapsedMilliseconds, correlationId);

            return response;
        }
        catch (Exception ex)
        {
            // 4. Trap anomalies to log diagnostic timings before letting them bubble up
            stopwatch.Stop();

            logger.LogError(ex,
                "Failed {RequestName} after {ElapsedMs}ms (cid={CorrelationId})",
                requestName, stopwatch.ElapsedMilliseconds, correlationId);

            throw;
        }
    }
}
