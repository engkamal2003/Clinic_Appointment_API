using Clinic_Appointment_API.Interfaces;
using Clinic_Appointment_API.Models;
using System;
using System.Web.Http;
using System.Net;
using System.IO;
using System.Web;


namespace Clinic_Appointment_API.Controllers
{
    [RoutePrefix("api/appointments")]
    public class AppointmentsController : ApiController
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll(int? status = null)
        {
            return Ok(_appointmentService.GetAll(status));
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IHttpActionResult GetById(Guid id)
        {
            var data = _appointmentService.GetById(id);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(Appointment appointment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = _appointmentService.Create(appointment);

            return Ok(new
            {
                Message = "Appointment created successfully",
                Id = id
            });
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IHttpActionResult Delete(Guid id)
        {
            _appointmentService.Delete(id);

            return Ok(new
            {
                Message = "Appointment deleted successfully",
                Id = id
            });
        }

        // Bonus: Upload Attachment
        [HttpPost]
        [Route("upload-attachment")]
        public IHttpActionResult UploadAttachment()
        {
            try
            {
                var request = HttpContext.Current.Request;

                string appointmentId = request.Form["appointmentId"];
                string noteText = request.Form["noteText"];

                if (string.IsNullOrWhiteSpace(appointmentId))
                    return BadRequest("AppointmentId is required.");

                if (request.Files.Count == 0)
                    return BadRequest("File is required.");

                var file = request.Files[0];

                using (var binaryReader = new BinaryReader(file.InputStream))
                {
                    byte[] fileBytes = binaryReader.ReadBytes(file.ContentLength);

                    var attachment = new AppointmentAttachment
                    {
                        AppointmentId = appointmentId,
                        FileName = file.FileName,
                        MimeType = file.ContentType,
                        Base64File = Convert.ToBase64String(fileBytes),
                        NoteText = noteText
                    };

                    var id = _appointmentService.UploadAttachment(attachment);

                    return Ok(new
                    {
                        Success = true,
                        Message = "Attachment uploaded successfully",
                        AttachmentId = id
                    });
                }
            }
            catch (Exception ex)
            {
                return Content(System.Net.HttpStatusCode.BadRequest, new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }
    }
}