using Clinic_Appointment_API.DTOs;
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
        private readonly ICrmWrapperService _crm;

        public DoctorService(ICrmWrapperService crmWrapperService)
        {
            _crm = crmWrapperService;
        }

        public List<DoctorDto> GetAll(string name = null)
        {
            var query = new QueryExpression("cis_doctor")
            {
                ColumnSet = new ColumnSet("cis_name", "cis_phonenumber", "cis_specialization")
            };

            if (!string.IsNullOrWhiteSpace(name))
                query.Criteria.AddCondition("cis_name", ConditionOperator.Like, $"%{name}%");

            var results = _crm.RetrieveMultiple(query);
            var list = new List<DoctorDto>();

            foreach (var entity in results.Entities)
                list.Add(MapDoctor(entity));

            return list;
        }

        public DoctorDto GetById(Guid id)
        {
            try
            {
                var entity = _crm.RetrieveById(
                    "cis_doctor", id,
                    new ColumnSet("cis_name", "cis_phonenumber", "cis_specialization")
                );

                return MapDoctor(entity);
            }
            catch
            {
                return null;
            }
        }

        public Guid Create(Doctor doctor)
        {
            var entity = new Entity("cis_doctor");

            entity["cis_name"] = doctor.Name;
            entity["cis_phonenumber"] = doctor.PhoneNumber;
            entity["cis_specialization"] = doctor.Specialization;

            return _crm.Create(entity);
        }

        public void Update(Guid id, Doctor doctor)
        {
            var entity = new Entity("cis_doctor");
            entity.Id = id;

            entity["cis_name"] = doctor.Name;
            entity["cis_phonenumber"] = doctor.PhoneNumber;
            entity["cis_specialization"] = doctor.Specialization;

            _crm.Update(entity);
        }

        public void Delete(Guid id)
        {
            _crm.Delete("cis_doctor", id);
        }

        private DoctorDto MapDoctor(Entity entity)
        {
            return new DoctorDto
            {
                Id = entity.Id,
                Name = entity.Contains("cis_name") ? entity["cis_name"]?.ToString() : null,
                PhoneNumber = entity.Contains("cis_phonenumber") ? entity["cis_phonenumber"]?.ToString() : null,
                Specialization = entity.Contains("cis_specialization") && entity.FormattedValues.Contains("cis_specialization")
                    ? entity.FormattedValues["cis_specialization"] : null
            };
        }
    }
}