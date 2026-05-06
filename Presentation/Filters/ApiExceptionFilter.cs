using System;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;
using System.Collections.Generic;
using Serilog;

namespace Clinic_Appointment_API.Filters
{
    public class ApiExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            Log.Error(context.Exception, "API Exception occurred");

            HttpStatusCode status;
            string message;

            switch (context.Exception)
            {
                case ArgumentNullException _:
                    status = HttpStatusCode.BadRequest;
                    message = "Invalid request data.";
                    break;

                case UnauthorizedAccessException _:
                    status = HttpStatusCode.Unauthorized;
                    message = "Unauthorized access.";
                    break;

                case KeyNotFoundException _:
                    status = HttpStatusCode.NotFound;
                    message = "Resource not found.";
                    break;

                case InvalidOperationException _:
                    status = HttpStatusCode.BadRequest;
                    message = "Invalid operation.";
                    break;

                default:
                    status = HttpStatusCode.InternalServerError;
                    message = "A server error occurred.";
                    break;
            }

            var response = context.Request.CreateResponse(status, new
            {
                Success = false,
                Message = message,
                Details = context.Exception.Message,
                Time = DateTime.Now
            });

            context.Response = response;
        }
    }
}