using Clinic_Appointment_API.Filters;
using Clinic_Appointment_API.Infrastructure;
using Clinic_Appointment_API.Interfaces;
using Clinic_Appointment_API.Services;
using System.Web.Http;
using Unity;
using Unity.Lifetime;
using Unity.WebApi;

namespace Clinic_Appointment_API.App_Start
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
            var container = new UnityContainer();

            container.RegisterType<ICrmConnectionService, CrmConnectionService>(new HierarchicalLifetimeManager());
            container.RegisterType<ICrmWrapperService, CrmWrapperService>(new HierarchicalLifetimeManager());

            container.RegisterType<IPatientService, PatientService>(new HierarchicalLifetimeManager());
            container.RegisterType<IDoctorService, DoctorService>(new HierarchicalLifetimeManager());
            container.RegisterType<IAppointmentService, AppointmentService>(new HierarchicalLifetimeManager());
            container.RegisterType<AttachmentRequestService>();

            container.RegisterType<ApiExceptionFilter>();

            container.RegisterType<ApiExceptionFilter>();

            GlobalConfiguration.Configuration.DependencyResolver =
                new UnityDependencyResolver(container);
        }
    }
}