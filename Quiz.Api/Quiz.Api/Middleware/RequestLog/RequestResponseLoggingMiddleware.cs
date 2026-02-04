using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace Quiz.Api.Middleware.RequestLog;

public sealed class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false
    };

    private const int MaxBodyCharsToLog = 4000;

    public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        var traceId = context.TraceIdentifier;

        string? requestBody = null;
        string? responseBody = null;

        try
        {
            requestBody = await TryReadRequestBodyAsync(context);

            var originalBodyStream = context.Response.Body;
            await using var responseBuffer = new MemoryStream();
            context.Response.Body = responseBuffer;

            await _next(context);

            responseBody = await TryReadResponseBodyAsync(context, responseBuffer, originalBodyStream);

            sw.Stop();

            _logger.LogInformation(
                "HTTP {Method} {Path} => {StatusCode} in {ElapsedMs}ms | TraceId={TraceId} | Req={ReqBody} | Res={ResBody}",
                context.Request.Method,
                context.Request.Path.Value,
                context.Response.StatusCode,
                sw.ElapsedMilliseconds,
                traceId,
                requestBody ?? "(no-body)",
                responseBody ?? "(no-body)"
            );
        }
        catch (Exception ex)
        {
            sw.Stop();

            _logger.LogError(
                ex,
                "HTTP ERROR {Method} {Path} in {ElapsedMs}ms | TraceId={TraceId} | Req={ReqBody}",
                context.Request.Method,
                context.Request.Path.Value,
                sw.ElapsedMilliseconds,
                traceId,
                requestBody ?? "(no-body)"
            );

            throw;
        }
    }

    private async Task<string?> TryReadRequestBodyAsync(HttpContext context)
    {

        if (!IsJson(context.Request.ContentType)) return null;

 
        context.Request.EnableBuffering();

        if (context.Request.ContentLength is > 1_000_000) 
            return "(request body too large - skipped)";

        using var reader = new StreamReader(
            context.Request.Body,
            encoding: Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            bufferSize: 1024,
            leaveOpen: true
        );

        var body = await reader.ReadToEndAsync();
        context.Request.Body.Position = 0;

        if (string.IsNullOrWhiteSpace(body)) return null;

        body = MaskIfNeeded(context, body);
        return Truncate(body);
    }

    private async Task<string?> TryReadResponseBodyAsync(HttpContext context, MemoryStream responseBuffer, Stream originalBodyStream)
    {
        responseBuffer.Position = 0;

        string? body = null;

        if (IsJson(context.Response.ContentType))
        {
            using var reader = new StreamReader(responseBuffer, Encoding.UTF8, leaveOpen: true);
            body = await reader.ReadToEndAsync();

            body = MaskIfNeeded(context, body);
            body = Truncate(body);
        }

        responseBuffer.Position = 0;
        await responseBuffer.CopyToAsync(originalBodyStream);
        context.Response.Body = originalBodyStream;

        return body;
    }

    private static bool IsJson(string? contentType)
        => !string.IsNullOrWhiteSpace(contentType) &&
           contentType.Contains("application/json", StringComparison.OrdinalIgnoreCase);

    private static string Truncate(string s)
        => s.Length <= MaxBodyCharsToLog ? s : s[..MaxBodyCharsToLog] + "...(truncated)";

    private static string MaskIfNeeded(HttpContext context, string json)
    {

        //  route attempts
        // if (context.Request.Path.Value?.Contains("/attempts", StringComparison.OrdinalIgnoreCase) == true)
        // {
        //     // ------
        // }

        return json;
    }
}
