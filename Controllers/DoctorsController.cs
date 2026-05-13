
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Simple_ClinicBL.DTOs.Doctor;
using Simple_ClinicBL.Services.Doctorservice;
namespace Simple_Clinic.Controllers;





[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var doctors = await _doctorService.GetAllAsync();
        return Ok(doctors);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var doctor = await _doctorService.GetByIdAsync(id);

        if (doctor == null)
            return NotFound("Doctor not found");

        return Ok(doctor);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDoctorDTO dto)
    {
        var createdDoctor = await _doctorService.CreateAsync(dto);
        return Ok(createdDoctor);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDoctorDTO dto)
    {
        var updated = await _doctorService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound("Doctor not found");

        return Ok("Doctor updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _doctorService.DeleteAsync(id);

        if (!deleted)
            return NotFound("Doctor not found");

        return Ok("Doctor deleted successfully");
    }
}