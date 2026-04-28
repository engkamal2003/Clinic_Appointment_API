using System;
using System.Collections.Generic;
using Clinic_Appointment_API.Models;

namespace Clinic_Appointment_API.Interfaces
{
    public interface IDoctorService
    {
        List<object> GetAll(string name = null);

        object GetById(Guid id);

        Guid Create(Doctor doctor);

        void Update(Guid id, Doctor doctor);

        void Delete(Guid id);
    }
}