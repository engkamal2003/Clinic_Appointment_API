using System.Web.Http;
using Clinic_Appointment_API.Filters;

namespace Clinic_Appointment_API
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Global Exception Handling
            config.Filters.Add(new ApiExceptionFilter());

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}