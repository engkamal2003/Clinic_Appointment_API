using System;

namespace Clinic_Appointment_API.DTOs
{
    public class AppointmentDto
    {
        public Guid Id { get; set; }
        public string Doctor { get; set; }
        public string Patient { get; set; }
        public object DateAndTime { get; set; }
        public string Subject { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public int? StatusValue { get; set; }
    }
}