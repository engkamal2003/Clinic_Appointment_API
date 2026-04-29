using Clinic_Appointment_API.Interfaces;
using Clinic_Appointment_API.Models;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;

namespace Clinic_Appointment_API.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IOrganizationService _service;

        public AppointmentService(CrmConnectionService crmConnectionService)
        {
            _service = crmConnectionService.GetService();
        }

        // GET ALL
        public List<object> GetAll(int? status = null)
        {
            var query = new QueryExpression("cis_appointment")
            {
                ColumnSet = new ColumnSet(
                    "cis_doctor",
                    "cis_patient",
                    "cis_dateandtime",
                    "cis_subject",
                    "cis_name",
                    "cis_status"
                )
            };

            // 🔥 هنا المكان الصح
            if (status.HasValue)
            {
                if (status == 0)
                {
                    // Canceled (0 الجديد + 3 القديم)
                    query.Criteria.AddCondition(
                        "cis_status",
                        ConditionOperator.In,
                        new object[] { 0, 3 }
                    );
                }
                else
                {
                    // أي قيمة تانية عادي
                    query.Criteria.AddCondition(
                        "cis_status",
                        ConditionOperator.Equal,
                        status.Value
                    );
                }
            }

            var results = _service.RetrieveMultiple(query);
            var list = new List<object>();

            foreach (var entity in results.Entities)
            {
                list.Add(MapAppointment(entity));
            }

            return list;
        }

        // GET BY ID
        public object GetById(Guid id)
        {
            try
            {
                var entity = _service.Retrieve(
                    "cis_appointment",
                    id,
                    new ColumnSet(
                        "cis_doctor",
                        "cis_patient",
                        "cis_dateandtime",
                        "cis_subject",
                        "cis_name",
                        "cis_status"
                    )
                );

                return MapAppointment(entity);
            }
            catch
            {
                return null;
            }
        }

        // CREATE
        public Guid Create(Appointment appointment)
        {
            var entity = new Entity("cis_appointment");

            entity["cis_doctor"] = new EntityReference(
                "cis_doctor",
                new Guid(appointment.DoctorId)
            );

            entity["cis_patient"] = new EntityReference(
                "cis_patient",
                new Guid(appointment.PatientId)
            );

            entity["cis_dateandtime"] = appointment.DateAndTime;

            // Subject (OptionSet)
            if (appointment.Subject.HasValue)
                entity["cis_subject"] = new OptionSetValue(appointment.Subject.Value);

            // Notes (Text)
            if (!string.IsNullOrWhiteSpace(appointment.Notes))
                entity["cis_name"] = appointment.Notes;

            // Status (OptionSet)
            if (appointment.Status.HasValue)
                entity["cis_status"] = new OptionSetValue(appointment.Status.Value);

            return _service.Create(entity);
        }

        // DELETE
        public void Delete(Guid id)
        {
            _service.Delete("cis_appointment", id);
        }

        // =========================
        // Mapping
        // =========================
        private object MapAppointment(Entity entity)
        {
            return new
            {
                Id = entity.Id,

                Doctor = entity.Contains("cis_doctor")
                    ? ((EntityReference)entity["cis_doctor"]).Name
                    : null,

                Patient = entity.Contains("cis_patient")
                    ? ((EntityReference)entity["cis_patient"]).Name
                    : null,

                DateAndTime = entity.Contains("cis_dateandtime")
                    ? entity["cis_dateandtime"]
                    : null,

                // Subject (OptionSet → Text)
                Subject = entity.Contains("cis_subject") && entity.FormattedValues.Contains("cis_subject")
                    ? entity.FormattedValues["cis_subject"]
                    : null,

                // Notes (Text)
                Notes = entity.Contains("cis_name")
                    ? entity["cis_name"]?.ToString()
                    : null,

                // Status (OptionSet → Text)
                Status = entity.Contains("cis_status") && entity.FormattedValues.Contains("cis_status")
    ? entity.FormattedValues["cis_status"]
    : null,

                StatusValue = entity.Contains("cis_status")
    ? ((OptionSetValue)entity["cis_status"]).Value
    : (int?)null


            };
        }
    }
}