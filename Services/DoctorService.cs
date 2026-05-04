using Clinic_Appointment_API.Interfaces;
using Clinic_Appointment_API.Models;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;

namespace Clinic_Appointment_API.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IOrganizationService _service;

        public DoctorService(ICrmConnectionService crmConnectionService)
        {
            _service = crmConnectionService.GetService();
        }

        // GET ALL
        public List<object> GetAll(string name = null)
        {
            var query = new QueryExpression("cis_doctor")
            {
                ColumnSet = new ColumnSet("cis_name", "cis_phonenumber", "cis_specialization")
            };

            if (!string.IsNullOrWhiteSpace(name))
            {
                query.Criteria.AddCondition("cis_name", ConditionOperator.Like, $"%{name}%");
            }

            var results = _service.RetrieveMultiple(query);
            var list = new List<object>();

            foreach (var entity in results.Entities)
            {
                list.Add(new
                {
                    Id = entity.Id,
                    Name = entity.Contains("cis_name") ? entity["cis_name"]?.ToString() : null,
                    PhoneNumber = entity.Contains("cis_phonenumber") ? entity["cis_phonenumber"]?.ToString() : null,
                    Specialization = entity.Contains("cis_specialization") && entity.FormattedValues.Contains("cis_specialization")
    ? entity.FormattedValues["cis_specialization"]
    : null
                });
            }

            return list;
        }

        // GET BY ID
        public object GetById(Guid id)
        {
            try
            {
                var entity = _service.Retrieve(
                    "cis_doctor",
                    id,
                    new ColumnSet("cis_name", "cis_phonenumber", "cis_specialization")
                );

                return new
                {
                    Id = entity.Id,
                    Name = entity.Contains("cis_name") ? entity["cis_name"]?.ToString() : null,
                    PhoneNumber = entity.Contains("cis_phonenumber") ? entity["cis_phonenumber"]?.ToString() : null,
                    Specialization = entity.Contains("cis_specialization") && entity.FormattedValues.Contains("cis_specialization")
    ? entity.FormattedValues["cis_specialization"]
    : null
                };
            }
            catch
            {
                return null;
            }
        }

        // CREATE
        public Guid Create(Doctor doctor)
        {
            var entity = new Entity("cis_doctor");

            entity["cis_name"] = doctor.Name;
            entity["cis_phonenumber"] = doctor.PhoneNumber;
            entity["cis_specialization"] = doctor.Specialization;

            return _service.Create(entity);
        }

        // UPDATE
        public void Update(Guid id, Doctor doctor)
        {
            var entity = new Entity("cis_doctor");
            entity.Id = id;

            entity["cis_name"] = doctor.Name;
            entity["cis_phonenumber"] = doctor.PhoneNumber;
            entity["cis_specialization"] = doctor.Specialization;

            _service.Update(entity);
        }

        // DELETE
        public void Delete(Guid id)
        {
            _service.Delete("cis_doctor", id);
        }
    }
}