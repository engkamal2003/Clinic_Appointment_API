using Clinic_Appointment_API.Interfaces;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Tooling.Connector;
using System;
using System.Configuration;

namespace Clinic_Appointment_API.Services
{
    public class CrmConnectionService : ICrmConnectionService
    {
        private readonly IOrganizationService _service;

        public CrmConnectionService()
        {
            string authType = ConfigurationManager.AppSettings["CrmAuthType"];
            string url = ConfigurationManager.AppSettings["CrmUrl"];
            string domain = ConfigurationManager.AppSettings["CrmDomain"];
            string username = ConfigurationManager.AppSettings["CrmUsername"];
            string password = ConfigurationManager.AppSettings["CrmPassword"];

            if (string.IsNullOrWhiteSpace(authType) ||
                string.IsNullOrWhiteSpace(url) ||
                string.IsNullOrWhiteSpace(domain) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new Exception("CRM connection settings are missing in Web.config");
            }

            string connectionString =
                $"AuthType={authType};" +
                $"Url={url};" +
                $"Domain={domain};" +
                $"Username={username};" +
                $"Password={password};";

            var crmClient = new CrmServiceClient(connectionString);

            if (!crmClient.IsReady)
            {
                throw new Exception("CRM Connection Failed: " + crmClient.LastCrmError);
            }

            _service = crmClient.OrganizationServiceProxy
                       ?? (IOrganizationService)crmClient.OrganizationWebProxyClient;
        }

        public IOrganizationService GetService()
        {
            return _service;
        }
    }
}