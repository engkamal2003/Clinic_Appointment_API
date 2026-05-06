using System;
using System.Web.Http;
using System.Web.Mvc;
using Clinic_Appointment_API.App_Start;
using Serilog;

namespace Clinic_Appointment_API
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(
                    @"C:\Temp\ClinicLogs\log-.txt",
                    rollingInterval: RollingInterval.Day
                )
                .CreateLogger();

            Log.Information("=== API STARTED ===");

            AreaRegistration.RegisterAllAreas();
            UnityConfig.RegisterComponents();
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }

        protected void Application_Error()
        {
            var exception = Server.GetLastError();

            Log.Error(exception, "Unhandled application error");
        }

        protected void Application_End()
        {
            Log.Information("Clinic Appointment API stopped");
            Log.CloseAndFlush();
        }
    }
}