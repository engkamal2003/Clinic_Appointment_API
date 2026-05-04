using Clinic_Appointment_API.DTOs;
using Clinic_Appointment_API.Models;
using System;
using System.Collections.Generic;

namespace Clinic_Appointment_API.Interfaces
{
    public interface IAppointmentService
    {
        List<AppointmentDto> GetAll(int? status = null);
        AppointmentDto GetById(Guid id);
        Guid Create(Appointment appointment);
        void Delete(Guid id);
        Guid UploadAttachment(AppointmentAttachment attachment);
        List<AttachmentDto> GetAttachments(Guid appointmentId);
    }
}