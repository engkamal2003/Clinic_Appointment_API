using System;

namespace Clinic_Appointment_API.Models
{
    public class Appointment
    {
        public string DoctorId { get; set; }
        public string PatientId { get; set; }
        public DateTime DateAndTime { get; set; }

        public int? Subject { get; set; }   // OptionSet
        public string Notes { get; set; }   // Text
        public int? Status { get; set; }    // OptionSet
    }
}