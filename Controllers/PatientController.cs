
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Simple_ClinicBL.DTOs.Doctor;
using Simple_ClinicBL.DTOs.patient;
using Simple_ClinicBL.Services.Patientservice;
using Simple_ClinicDL.Entity;




namespace Simple_Clinic.Controllers
{

    [Authorize]
    [ApiController]
[Route("api/[controller]")]
    public class PatientController:ControllerBase
    {
        private readonly IPatientService _patientService;


        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var patients = await _patientService.GetAllAsync();
            return Ok(patients);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var patient = await _patientService.GetByIdAsync(id);

            if (patient == null)
                return NotFound("patient not found");

            return Ok(patient);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePatientDTO dto)
        {
            var createdpatient = await _patientService.CreateAsync(dto);
            return Ok(createdpatient);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePatientDTO dto)
        {
            var updated = await _patientService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound("patient not found");

            return Ok("patient updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _patientService.DeleteAsync(id);

            if (!deleted)
                return NotFound("patient not found");

            return Ok("patient deleted successfully");
        }
    }
}
