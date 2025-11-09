using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace IntegratedPayment.Web.Controllers;

public class CustomExceptionFilterAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        var logger =
            context.HttpContext.RequestServices
                .GetRequiredService<ILogger<CustomExceptionFilterAttribute>>();
        switch (context.Exception)
        {
            case ArgumentException paymentEventException:
                logger.LogWarning(paymentEventException, "Bad Request");
                Dictionary<string, string> errors = new()
                {
                    { "message", paymentEventException.Message }
                };
                context.Result = new ObjectResult(errors)
                {
                    StatusCode = 400
                };
                break;
            default:
                logger.LogError(context.Exception, "Unhandled Exception");
                context.Result = new ObjectResult("Internal Server Error")
                {
                    StatusCode = 500
                };
                break;
        }

        // Mark the exception as handled
        context.ExceptionHandled = true;

        base.OnException(context);
    }
}
