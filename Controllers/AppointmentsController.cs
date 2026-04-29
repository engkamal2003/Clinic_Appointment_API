using Clinic_Appointment_API.Interfaces;
using Clinic_Appointment_API.Models;
using System;
using System.Web.Http;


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
    }
}