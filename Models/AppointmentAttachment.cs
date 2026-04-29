namespace Clinic_Appointment_API.Models
{
    public class AppointmentAttachment
    {
        public string AppointmentId { get; set; }
        public string FileName { get; set; }
        public string MimeType { get; set; }
        public string Base64File { get; set; }
        public string NoteText { get; set; }
    }
}