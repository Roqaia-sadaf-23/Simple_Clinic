using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Simple_ClinicBL.DTOs.Appintment;
using Simple_ClinicBL.Services.Appointmentservice;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var appointments = await _appointmentService.GetAllAsync();
        return Ok(appointments);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var appointment = await _appointmentService.GetByIdAsync(id);

        if (appointment == null)
            return NotFound("Appointment not found");

        return Ok(appointment);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentDTO dto)
    {
        var created = await _appointmentService.CreateAsync(dto);
        return Ok(created);
    }
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAppointmentDTO dto)
    {
        var updated = await _appointmentService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound("Appointment not found");

        return Ok("Appointment updated successfully");
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] ChangeAppointmentStatusDTO dto)
    {
        var updated = await _appointmentService.ChangeStatusAsync(id, dto);

        if (!updated)
            return NotFound("Appointment not found");

        return Ok("Appointment status updated successfully");
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _appointmentService.DeleteAsync(id);

        if (!deleted)
            return NotFound("Appointment not found");

        return Ok("Appointment deleted successfully");
    }
}