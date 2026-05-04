using Clinic_Appointment_API.Interfaces;
using Clinic_Appointment_API.Models;
using System;
using System.Net;
using System.Web.Http;

namespace Clinic_Appointment_API.Controllers
{
    [RoutePrefix("api/doctors")]
    public class DoctorsController : BaseApiController
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll(string name = null)
        {
            var data = _doctorService.GetAll(name);

            return Success(data, "Doctors retrieved successfully");
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IHttpActionResult GetById(Guid id)
        {
            var data = _doctorService.GetById(id);

            if (data == null)
                return Fail("Doctor not found", HttpStatusCode.NotFound);

            return Success(data, "Doctor retrieved successfully");
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(Doctor doctor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = _doctorService.Create(doctor);

            return Success(new { Id = id }, "Doctor created successfully");
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IHttpActionResult Update(Guid id, Doctor doctor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _doctorService.Update(id, doctor);

            return Success(new { Id = id }, "Doctor updated successfully");
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IHttpActionResult Delete(Guid id)
        {
            _doctorService.Delete(id);

            return Success(new { Id = id }, "Doctor deleted successfully");
        }
    }
}