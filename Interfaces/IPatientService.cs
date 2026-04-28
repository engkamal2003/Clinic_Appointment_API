using System;
using System.Collections.Generic;
using Clinic_Appointment_API.Models;

namespace Clinic_Appointment_API.Interfaces
{
    public interface IPatientService
    {
        List<object> GetAll(string name = null);
        object GetById(Guid id);
        Guid Create(Patient patient);
        void Update(Guid id, Patient patient);
        void Delete(Guid id);
    }
}