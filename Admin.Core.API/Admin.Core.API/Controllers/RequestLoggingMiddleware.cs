using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    private static readonly TimeZoneInfo IST = TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        // Request details
        string method = context.Request.Method;
        string path = $"{context.Request.Scheme}://{context.Request.Host}{context.Request.Path}{context.Request.QueryString}";
        string correlationId = context.TraceIdentifier;
        string ip = context.Connection.RemoteIpAddress?.ToString();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            var statusCode = context.Response?.StatusCode;
            string istTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, IST)
                                          .ToString("yyyy-MM-dd HH:mm:ss");

            _logger.LogInformation(
                "{Time} [{Correlation}] {Method} {Url} responded {StatusCode} in {Duration} ms from {IP}",
                istTime,
                correlationId,
                method,
                path,
                statusCode,
                stopwatch.Elapsed.TotalMilliseconds,
                ip
            );
        }
    }
}
