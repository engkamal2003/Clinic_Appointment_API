using Clinic_Appointment_API.Interfaces;
using Clinic_Appointment_API.Models;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;

namespace Clinic_Appointment_API.Services
{
    public class PatientService : IPatientService
    {
        private readonly IOrganizationService _service;

        public PatientService(ICrmConnectionService crmConnectionService)
        {
            _service = crmConnectionService.GetService();
        }

        public List<object> GetAll(string name = null)
        {
            var query = new QueryExpression("cis_patient")
            {
                ColumnSet = new ColumnSet(
                    "cis_name",
                    "cis_phone",
                    "cis_email",
                    "cis_address",
                    "cis_gender",
                    "cis_nationality",
                    "cis_dateofbirth"
                )
            };

            if (!string.IsNullOrWhiteSpace(name))
            {
                query.Criteria.AddCondition("cis_name", ConditionOperator.Like, $"%{name}%");
            }

            var results = _service.RetrieveMultiple(query);
            var patients = new List<object>();

            foreach (var entity in results.Entities)
            {
                patients.Add(new
                {
                    Id = entity.Id,
                    Name = entity.Contains("cis_name") ? entity["cis_name"]?.ToString() : null,
                    Phone = entity.Contains("cis_phone") ? entity["cis_phone"]?.ToString() : null,
                    Email = entity.Contains("cis_email") ? entity["cis_email"]?.ToString() : null,
                    Address = entity.Contains("cis_address") ? entity["cis_address"]?.ToString() : null,
                    Gender = entity.Contains("cis_gender") && entity.FormattedValues.Contains("cis_gender")
    ? entity.FormattedValues["cis_gender"]
    : null,
                    Nationality = entity.Contains("cis_nationality") ? entity["cis_nationality"]?.ToString() : null,
                    DateOfBirth = entity.Contains("cis_dateofbirth") ? entity["cis_dateofbirth"] : null
                });
            }

            return patients;
        }

        public object GetById(Guid id)
        {
            try
            {
                var entity = _service.Retrieve(
                    "cis_patient",
                    id,
                    new ColumnSet(
                        "cis_name",
                        "cis_phone",
                        "cis_email",
                        "cis_address",
                        "cis_gender",
                        "cis_nationality",
                        "cis_dateofbirth"
                    )
                );

                return new
                {
                    Id = entity.Id,
                    Name = entity.Contains("cis_name") ? entity["cis_name"]?.ToString() : null,
                    Phone = entity.Contains("cis_phone") ? entity["cis_phone"]?.ToString() : null,
                    Email = entity.Contains("cis_email") ? entity["cis_email"]?.ToString() : null,
                    Address = entity.Contains("cis_address") ? entity["cis_address"]?.ToString() : null,
                    Gender = entity.Contains("cis_gender") && entity.FormattedValues.Contains("cis_gender")
    ? entity.FormattedValues["cis_gender"]
    : null,
                    Nationality = entity.Contains("cis_nationality") ? entity["cis_nationality"]?.ToString() : null,
                    DateOfBirth = entity.Contains("cis_dateofbirth") ? entity["cis_dateofbirth"] : null
                };
            }
            catch
            {
                return null;
            }
        }

        public Guid Create(Patient patient)
        {
            var entity = new Entity("cis_patient");

            entity["cis_name"] = patient.Name;
            entity["cis_phone"] = patient.Phone;
            entity["cis_email"] = patient.Email;
            entity["cis_address"] = patient.Address;
            entity["cis_gender"] = patient.Gender;
            entity["cis_nationality"] = patient.Nationality;

            if (patient.DateOfBirth.HasValue)
                entity["cis_dateofbirth"] = patient.DateOfBirth.Value;

            return _service.Create(entity);
        }

        public void Update(Guid id, Patient patient)
        {
            var entity = new Entity("cis_patient");
            entity.Id = id;

            entity["cis_name"] = patient.Name;
            entity["cis_phone"] = patient.Phone;
            entity["cis_email"] = patient.Email;
            entity["cis_address"] = patient.Address;
            entity["cis_gender"] = patient.Gender;
            entity["cis_nationality"] = patient.Nationality;

            if (patient.DateOfBirth.HasValue)
                entity["cis_dateofbirth"] = patient.DateOfBirth.Value;

            _service.Update(entity);
        }

        public void Delete(Guid id)
        {
            _service.Delete("cis_patient", id);
        }
    }
}