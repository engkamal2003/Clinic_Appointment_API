using Clinic_Appointment_API.Interfaces;
using Clinic_Appointment_API.Models;
using System;
using System.Web.Http;

namespace Clinic_Appointment_API.Controllers
{
    [RoutePrefix("api/doctors")]
    public class DoctorsController : ApiController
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
            return Ok(_doctorService.GetAll(name));
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IHttpActionResult GetById(Guid id)
        {
            var data = _doctorService.GetById(id);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(Doctor doctor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = _doctorService.Create(doctor);

            return Ok(new
            {
                Message = "Doctor created successfully",
                Id = id
            });
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IHttpActionResult Update(Guid id, Doctor doctor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _doctorService.Update(id, doctor);

            return Ok(new
            {
                Message = "Doctor updated successfully",
                Id = id
            });
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IHttpActionResult Delete(Guid id)
        {
            _doctorService.Delete(id);

            return Ok(new
            {
                Message = "Doctor deleted successfully",
                Id = id
            });
        }
    }
}