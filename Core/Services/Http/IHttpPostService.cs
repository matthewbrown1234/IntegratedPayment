namespace IntegratedPayment.Core.Services.Http;

public interface IHttpPostService
{
    Task<HttpResult> MakePostRequest(string apiUrl, HttpContent? content, double timeoutInMilli);


    HttpContent CreateXmlHttpContent(string xmlBody);
}

