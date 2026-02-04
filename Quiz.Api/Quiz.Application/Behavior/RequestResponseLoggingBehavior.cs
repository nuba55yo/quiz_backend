using System.Diagnostics;
using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Quiz.Application.Behaviors;

public sealed class RequestResponseLoggingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<RequestResponseLoggingBehavior<TRequest, TResponse>> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false
    };

    private const int MaxChars = 4000;

    public RequestResponseLoggingBehavior(ILogger<RequestResponseLoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        CancellationToken cancellationToken,
        RequestHandlerDelegate<TResponse> next)
    {
        var sw = Stopwatch.StartNew();
        var name = typeof(TRequest).Name;

        _logger.LogInformation("APP REQ {Name} => {Payload}", name, Trunc(Json(request)));

        try
        {
            var response = await next();
            sw.Stop();

            _logger.LogInformation(
                "APP RES {Name} in {ElapsedMs}ms => {Payload}",
                name,
                sw.ElapsedMilliseconds,
                Trunc(Json(response))
            );

            return response;
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "APP ERR {Name} in {ElapsedMs}ms", name, sw.ElapsedMilliseconds);
            throw;
        }
    }

    private static string Json(object? obj)
        => obj is null ? "null" : JsonSerializer.Serialize(obj, JsonOptions);

    private static string Trunc(string s)
        => s.Length <= MaxChars ? s : s[..MaxChars] + "...(truncated)";
}
