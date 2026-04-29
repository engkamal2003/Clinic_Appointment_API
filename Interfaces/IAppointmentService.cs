using Clinic_Appointment_API.Models;
using System;
using System.Collections.Generic;

namespace Clinic_Appointment_API.Interfaces
{
    public interface IAppointmentService
    {
        List<object> GetAll(int? status = null);

        object GetById(Guid id);

        Guid Create(Appointment appointment);

        void Delete(Guid id);

        Guid UploadAttachment(AppointmentAttachment attachment);
    }
}