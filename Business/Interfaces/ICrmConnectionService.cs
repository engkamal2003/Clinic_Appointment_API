using Microsoft.Xrm.Sdk;

namespace Clinic_Appointment_API.Interfaces
{
    public interface ICrmConnectionService
    {
        IOrganizationService GetService();
    }
}
