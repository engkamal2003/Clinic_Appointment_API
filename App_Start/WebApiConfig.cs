using Clinic_Appointment_API.Filters;
using System.Web.Http;

namespace Clinic_Appointment_API
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            var exceptionFilter = (ApiExceptionFilter)config.DependencyResolver.GetService(typeof(ApiExceptionFilter));
            config.Filters.Add(exceptionFilter);

            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}