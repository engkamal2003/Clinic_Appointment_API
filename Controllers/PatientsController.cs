using System;
using System.Web.Http;
using Clinic_Appointment_API.Interfaces;
using Clinic_Appointment_API.Models;

namespace Clinic_Appointment_API.Controllers
{
    [RoutePrefix("api/patients")]
    public class PatientsController : ApiController
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll(string name = null)
        {
            return Ok(_patientService.GetAll(name));
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IHttpActionResult GetById(Guid id)
        {
            var data = _patientService.GetById(id);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(Patient patient)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = _patientService.Create(patient);

            return Ok(new
            {
                Message = "Patient created successfully",
                Id = id
            });
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IHttpActionResult Update(Guid id, Patient patient)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _patientService.Update(id, patient);

            return Ok(new
            {
                Message = "Patient updated successfully",
                Id = id
            });
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IHttpActionResult Delete(Guid id)
        {
            _patientService.Delete(id);

            return Ok(new
            {
                Message = "Patient deleted successfully",
                Id = id
            });
        }
    }
}