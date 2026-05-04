using Clinic_Appointment_API.Models;
using System;
using System.IO;
using System.Web;

namespace Clinic_Appointment_API.Services
{
    public class AttachmentRequestService
    {
        public AppointmentAttachment BuildFromCurrentRequest()
        {
            var request = HttpContext.Current.Request;

            string appointmentId = request.Form["appointmentId"];
            string noteText = request.Form["noteText"];

            if (string.IsNullOrWhiteSpace(appointmentId))
                throw new Exception("AppointmentId is required.");

            if (request.Files.Count == 0)
                throw new Exception("File is required.");

            var file = request.Files[0];

            using (var binaryReader = new BinaryReader(file.InputStream))
            {
                byte[] fileBytes = binaryReader.ReadBytes(file.ContentLength);

                return new AppointmentAttachment
                {
                    AppointmentId = appointmentId,
                    FileName = file.FileName,
                    MimeType = file.ContentType,
                    Base64File = Convert.ToBase64String(fileBytes),
                    NoteText = noteText
                };
            }
        }
    }
}