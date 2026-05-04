using Clinic_Appointment_API.Interfaces;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;

namespace Clinic_Appointment_API.Infrastructure
{
    public class CrmWrapperService : ICrmWrapperService
    {
        private readonly IOrganizationService _service;

        public CrmWrapperService(ICrmConnectionService crmConnectionService)
        {
            _service = crmConnectionService.GetService();
        }

        public EntityCollection RetrieveMultiple(QueryExpression query)
        {
            return _service.RetrieveMultiple(query);
        }

        public Entity RetrieveById(string entityLogicalName, Guid id, ColumnSet columns)
        {
            return _service.Retrieve(entityLogicalName, id, columns);
        }

        public Guid Create(Entity entity)
        {
            return _service.Create(entity);
        }

        public void Update(Entity entity)
        {
            _service.Update(entity);
        }

        public void Delete(string entityLogicalName, Guid id)
        {
            _service.Delete(entityLogicalName, id);
        }
    }
}