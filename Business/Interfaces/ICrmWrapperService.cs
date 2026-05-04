using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;

namespace Clinic_Appointment_API.Interfaces
{
    public interface ICrmWrapperService
    {
        EntityCollection RetrieveMultiple(QueryExpression query);
        Entity RetrieveById(string entityLogicalName, Guid id, ColumnSet columns);
        Guid Create(Entity entity);
        void Update(Entity entity);
        void Delete(string entityLogicalName, Guid id);
    }
}