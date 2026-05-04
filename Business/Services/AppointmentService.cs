using Clinic_Appointment_API.DTOs;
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
        private readonly ICrmWrapperService _crm;

        public AppointmentService(ICrmWrapperService crmWrapperService)
        {
            _crm = crmWrapperService;
        }

        public List<AppointmentDto> GetAll(int? status = null)
        {
            var query = new QueryExpression("cis_appointment")
            {
                ColumnSet = new ColumnSet(
                    "cis_doctor", "cis_patient", "cis_dateandtime",
                    "cis_subject", "cis_name", "cis_status"
                )
            };

            if (status.HasValue)
            {
                if (status == 0)
                    query.Criteria.AddCondition("cis_status", ConditionOperator.In, new object[] { 0, 3 });
                else
                    query.Criteria.AddCondition("cis_status", ConditionOperator.Equal, status.Value);
            }

            var results = _crm.RetrieveMultiple(query);
            var list = new List<AppointmentDto>();

            foreach (var entity in results.Entities)
                list.Add(MapAppointment(entity));

            return list;
        }

        public AppointmentDto GetById(Guid id)
        {
            try
            {
                var entity = _crm.RetrieveById(
                    "cis_appointment", id,
                    new ColumnSet(
                        "cis_doctor", "cis_patient", "cis_dateandtime",
                        "cis_subject", "cis_name", "cis_status"
                    )
                );

                return MapAppointment(entity);
            }
            catch
            {
                return null;
            }
        }

        public Guid Create(Appointment appointment)
        {
            var entity = new Entity("cis_appointment");

            entity["cis_doctor"] = new EntityReference("cis_doctor", new Guid(appointment.DoctorId));
            entity["cis_patient"] = new EntityReference("cis_patient", new Guid(appointment.PatientId));
            entity["cis_dateandtime"] = appointment.DateAndTime;

            if (appointment.Subject.HasValue)
                entity["cis_subject"] = new OptionSetValue(appointment.Subject.Value);

            if (!string.IsNullOrWhiteSpace(appointment.Notes))
                entity["cis_name"] = appointment.Notes;

            if (appointment.Status.HasValue)
                entity["cis_status"] = new OptionSetValue(appointment.Status.Value);

            return _crm.Create(entity);
        }

        public void Delete(Guid id)
        {
            _crm.Delete("cis_appointment", id);
        }

        public Guid UploadAttachment(AppointmentAttachment attachment)
        {
            byte[] newFileBytes = Convert.FromBase64String(attachment.Base64File);

            int maxFilesCount = 3;
            int maxTotalSize = 3 * 1024 * 1024;

            var query = new QueryExpression("annotation")
            {
                ColumnSet = new ColumnSet("documentbody")
            };
            query.Criteria.AddCondition("objectid", ConditionOperator.Equal, new Guid(attachment.AppointmentId));

            var existingAttachments = _crm.RetrieveMultiple(query);

            if (existingAttachments.Entities.Count >= maxFilesCount)
                throw new Exception("You cannot upload more than 3 attachments for this appointment.");

            int currentTotalSize = 0;
            foreach (var item in existingAttachments.Entities)
            {
                if (item.Contains("documentbody"))
                {
                    string base64 = item["documentbody"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(base64))
                        currentTotalSize += Convert.FromBase64String(base64).Length;
                }
            }

            if (currentTotalSize + newFileBytes.Length > maxTotalSize)
                throw new Exception("Total attachments size cannot exceed 3 MB.");

            var note = new Entity("annotation");
            note["subject"] = attachment.FileName;
            note["notetext"] = attachment.NoteText;
            note["filename"] = attachment.FileName;
            note["mimetype"] = attachment.MimeType;
            note["documentbody"] = attachment.Base64File;
            note["objectid"] = new EntityReference("cis_appointment", new Guid(attachment.AppointmentId));
            note["objecttypecode"] = "cis_appointment";

            return _crm.Create(note);
        }

        public List<AttachmentDto> GetAttachments(Guid appointmentId)
        {
            var query = new QueryExpression("annotation")
            {
                ColumnSet = new ColumnSet("filename", "mimetype", "notetext", "filesize", "createdon")
            };
            query.Criteria.AddCondition("objectid", ConditionOperator.Equal, appointmentId);

            var results = _crm.RetrieveMultiple(query);
            var list = new List<AttachmentDto>();

            foreach (var entity in results.Entities)
            {
                list.Add(new AttachmentDto
                {
                    Id = entity.Id,
                    FileName = entity.Contains("filename") ? entity["filename"]?.ToString() : null,
                    MimeType = entity.Contains("mimetype") ? entity["mimetype"]?.ToString() : null,
                    NoteText = entity.Contains("notetext") ? entity["notetext"]?.ToString() : null,
                    FileSize = entity.Contains("filesize") ? entity["filesize"] : null,
                    CreatedOn = entity.Contains("createdon") ? entity["createdon"] : null
                });
            }

            return list;
        }

        private AppointmentDto MapAppointment(Entity entity)
        {
            return new AppointmentDto
            {
                Id = entity.Id,
                Doctor = entity.Contains("cis_doctor")
                    ? ((EntityReference)entity["cis_doctor"]).Name : null,
                Patient = entity.Contains("cis_patient")
                    ? ((EntityReference)entity["cis_patient"]).Name : null,
                DateAndTime = entity.Contains("cis_dateandtime") ? entity["cis_dateandtime"] : null,
                Subject = entity.Contains("cis_subject") && entity.FormattedValues.Contains("cis_subject")
                    ? entity.FormattedValues["cis_subject"] : null,
                Notes = entity.Contains("cis_name") ? entity["cis_name"]?.ToString() : null,
                Status = entity.Contains("cis_status") && entity.FormattedValues.Contains("cis_status")
                    ? entity.FormattedValues["cis_status"] : null,
                StatusValue = entity.Contains("cis_status")
                    ? ((OptionSetValue)entity["cis_status"]).Value : (int?)null
            };
        }
    }
}