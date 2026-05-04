using System;
using System.Collections.Generic;
using Clinic_Appointment_API.Models;
using Clinic_Appointment_API.DTOs;

namespace Clinic_Appointment_API.Interfaces
{
    public interface IPatientService
    {
        List<PatientDto> GetAll(string name = null);

        PatientDto GetById(Guid id);

        Guid Create(Patient patient);

        void Update(Guid id, Patient patient);

        void Delete(Guid id);
    }
}