using Serilog;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Clinic_Appointment_API.Filters
{
    public class ApiLoggingFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            var request = actionContext.Request;

            Log.Information(
                "API Request: {Method} {Url}",
                request.Method.Method,
                request.RequestUri
            );
        }

        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            var request = actionExecutedContext.Request;
            var statusCode = actionExecutedContext.Response?.StatusCode;

            Log.Information(
                "API Response: {Method} {Url} StatusCode={StatusCode}",
                request.Method.Method,
                request.RequestUri,
                statusCode
            );
        }
    }
}