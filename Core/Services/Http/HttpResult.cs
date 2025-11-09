using System.Net;
using System.Text.Json.Serialization;

namespace IntegratedPayment.Core.Services.Http;

public class HttpResult
{
    public HttpResultKind HttpResultKind { get; }
    public int? StatusCode { get; }
    public string? Data { get; }
    public string? ErrorMessage { get; }
    public long ElapsedMilliseconds { get; }
    public Exception? Exception { get; }

    public HttpResult(
        HttpResultKind httpResultKind,
        long elapsedMilliseconds,
        string? data = null,
        string? errorMessage = null,
        int? statusCode = null,
        Exception? exception = null
    )
    {
        HttpResultKind = httpResultKind;
        Data = data;
        ErrorMessage = errorMessage;
        StatusCode = statusCode;
        ElapsedMilliseconds = elapsedMilliseconds;
        Exception = exception;
    }
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum HttpResultKind
{
    Success,
    Failure,
    Timeout,
    Exception
}
