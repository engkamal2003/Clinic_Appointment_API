using System;

namespace Clinic_Appointment_API.DTOs
{
    public class AttachmentDto
    {
        public Guid Id { get; set; }
        public string FileName { get; set; }
        public string MimeType { get; set; }
        public string NoteText { get; set; }
        public object FileSize { get; set; }
        public object CreatedOn { get; set; }
    }
}