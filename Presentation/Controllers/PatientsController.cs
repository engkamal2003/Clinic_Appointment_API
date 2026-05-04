using System;
using System.Net;
using System.Web.Http;
using Clinic_Appointment_API.Interfaces;
using Clinic_Appointment_API.Models;

namespace Clinic_Appointment_API.Controllers
{
    [RoutePrefix("api/patients")]
    public class PatientsController : BaseApiController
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
            var data = _patientService.GetAll(name);

            return Success(data, "Patients retrieved successfully");
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IHttpActionResult GetById(Guid id)
        {
            var data = _patientService.GetById(id);

            if (data == null)
                return Fail("Patient not found", HttpStatusCode.NotFound);

            return Success(data, "Patient retrieved successfully");
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(Patient patient)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = _patientService.Create(patient);

            return Success(new { Id = id }, "Patient created successfully");
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IHttpActionResult Update(Guid id, Patient patient)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _patientService.Update(id, patient);

            return Success(new { Id = id }, "Patient updated successfully");
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IHttpActionResult Delete(Guid id)
        {
            _patientService.Delete(id);

            return Success(new { Id = id }, "Patient deleted successfully");
        }
    }
}