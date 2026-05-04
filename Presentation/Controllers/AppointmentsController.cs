using Clinic_Appointment_API.Interfaces;
using Clinic_Appointment_API.Models;
using Clinic_Appointment_API.Services;
using System;
using System.Net;
using System.Web.Http;

namespace Clinic_Appointment_API.Controllers
{
    [RoutePrefix("api/appointments")]
    public class AppointmentsController : BaseApiController
    {
        private readonly IAppointmentService _appointmentService;
        private readonly AttachmentRequestService _attachmentRequestService;

        public AppointmentsController(
            IAppointmentService appointmentService,
            AttachmentRequestService attachmentRequestService)
        {
            _appointmentService = appointmentService;
            _attachmentRequestService = attachmentRequestService;
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll(int? status = null)
        {
            var data = _appointmentService.GetAll(status);
            return Success(data, "Appointments retrieved successfully");
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IHttpActionResult GetById(Guid id)
        {
            var data = _appointmentService.GetById(id);

            if (data == null)
                return Fail("Appointment not found", HttpStatusCode.NotFound);

            return Success(data, "Appointment retrieved successfully");
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(Appointment appointment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = _appointmentService.Create(appointment);
            return Success(new { Id = id }, "Appointment created successfully");
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IHttpActionResult Delete(Guid id)
        {
            _appointmentService.Delete(id);
            return Success(new { Id = id }, "Appointment deleted successfully");
        }

        [HttpPost]
        [Route("upload-attachment")]
        public IHttpActionResult UploadAttachment()
        {
            try
            {
                var attachment = _attachmentRequestService.BuildFromCurrentRequest();
                var id = _appointmentService.UploadAttachment(attachment);

                return Success(new { AttachmentId = id }, "Attachment uploaded successfully");
            }
            catch (Exception ex)
            {
                return Fail(ex.Message);
            }
        }

        [HttpGet]
        [Route("{id:guid}/attachments")]
        public IHttpActionResult GetAttachments(Guid id)
        {
            var data = _appointmentService.GetAttachments(id);
            return Success(data, "Attachments retrieved successfully");
        }
    }
}