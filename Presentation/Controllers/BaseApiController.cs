using System.Net;
using System.Web.Http;
using Clinic_Appointment_API.Models;

namespace Clinic_Appointment_API.Controllers
{
    public class BaseApiController : ApiController
    {
        protected IHttpActionResult Success<T>(T data, string message)
        {
            return Ok(new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data
            });
        }

        protected IHttpActionResult Fail(string message, HttpStatusCode status = HttpStatusCode.BadRequest)
        {
            return Content(status, new ApiResponse<object>
            {
                Success = false,
                Message = message
            });
        }
    }
}