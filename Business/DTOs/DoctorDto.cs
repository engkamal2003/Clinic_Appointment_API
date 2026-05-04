using System;

namespace Clinic_Appointment_API.DTOs
{
    public class DoctorDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Specialization { get; set; }
    }
}