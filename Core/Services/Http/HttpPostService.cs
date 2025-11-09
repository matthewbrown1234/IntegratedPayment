using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Logging;

namespace IntegratedPayment.Core.Services.Http;

public class HttpPostService : IHttpPostService
{
    private readonly ILogger<HttpPostService> _logger;

    public HttpPostService(
        ILogger<HttpPostService> logger
    )
    {
        _logger = logger;
    }

    public async Task<HttpResult> MakePostRequest(
        string apiUrl,
        HttpContent? content,
        double timeoutInMilli
    )
    {
        using var apiUrlLogScope = _logger.BeginScope(
            new Dictionary<string, object?>()
            {
                ["apiUrl"] = apiUrl,
                ["content"] = content
            }
        );
        using var requestTimeoutCancellationTokenSource =
            new CancellationTokenSource(TimeSpan.FromMilliseconds(timeoutInMilli));
        var contentReadingCancellationToken = requestTimeoutCancellationTokenSource.Token;
        using var httpClient = new HttpClient();

        var stopwatch = Stopwatch.StartNew();
        try
        {

            var response = await httpClient.PostAsync(apiUrl, content,
                requestTimeoutCancellationTokenSource.Token);
            stopwatch.Stop();

            var responseContent =
                await response.Content.ReadAsStringAsync(contentReadingCancellationToken);
            using var responseContentLogScope =
                _logger.BeginScope(
                    new Dictionary<string, object?>()
                    {
                        ["responseContent"] = responseContent,
                        ["responseStatusCode"] = (int)response.StatusCode,
                        ["responseReasonPhrase"] = response.ReasonPhrase,
                        ["responseHeaders"] = response.Headers,
                        ["responseElapsedMilliseconds"] = stopwatch.ElapsedMilliseconds
                    }
                );
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Http Request to url: {0} generated a non successful status code {1}.",
                    apiUrl,
                    (int)response.StatusCode
                );

                return new HttpResult(
                    httpResultKind: HttpResultKind.Failure,
                    statusCode: (int)response.StatusCode,
                    errorMessage: response.ReasonPhrase,
                    elapsedMilliseconds: stopwatch.ElapsedMilliseconds,
                    data: responseContent
                );
            }

            _logger.LogInformation(
                "Request to {0} successful.", apiUrl
            );

            return new HttpResult(
                httpResultKind: HttpResultKind.Success,
                data: responseContent,
                elapsedMilliseconds: stopwatch.ElapsedMilliseconds,
                statusCode: (int)response.StatusCode
            );
        }
        catch (TaskCanceledException) // Handle timeout exception
        {
            using var responseContentLogScope =
                _logger.BeginScope(
                    new Dictionary<string, object?>()
                    {
                        ["responseElapsedMilliseconds"] = stopwatch.ElapsedMilliseconds
                    }
                );
            _logger.LogInformation(
                "Request to {0} timed out after {1} milliseconds.", apiUrl, timeoutInMilli
            );

            return new HttpResult(
                elapsedMilliseconds: stopwatch.ElapsedMilliseconds,
                httpResultKind: HttpResultKind.Timeout
            );
        }
        catch (Exception ex)
        {
            using var responseContentLogScope =
                _logger.BeginScope(
                    new Dictionary<string, object?>()
                    {
                        ["responseElapsedMilliseconds"] = stopwatch.ElapsedMilliseconds
                    }
                );
            _logger.LogError(ex, "Http Request to url:  {0}, failed with a Exception", apiUrl);

            return new HttpResult(
                httpResultKind: HttpResultKind.Exception,
                elapsedMilliseconds: stopwatch.ElapsedMilliseconds,
                exception: ex
            );
        }
    }

    public HttpContent CreateXmlHttpContent(string xmlBody)
    {
        return new StringContent(xmlBody, Encoding.UTF8, "application/xml");
    }
}
