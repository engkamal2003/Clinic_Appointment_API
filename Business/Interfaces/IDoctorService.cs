using System;
using System.Collections.Generic;
using Clinic_Appointment_API.Models;
using Clinic_Appointment_API.DTOs;

namespace Clinic_Appointment_API.Interfaces
{
    public interface IDoctorService
    {
        List<DoctorDto> GetAll(string name = null);
        DoctorDto GetById(Guid id);
        Guid Create(Doctor doctor);
        void Update(Guid id, Doctor doctor);
        void Delete(Guid id);
    }
}