using Microsoft.AspNetCore.Mvc;
using NailSalonManager.Application.DTOs;
using NailSalonManager.Application.Interfaces;

namespace NailSalonManager.ApiService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    private readonly ILogger<AppointmentsController> _logger;

    public AppointmentsController(
        IAppointmentService appointmentService,
        ILogger<AppointmentsController> logger)
    {
        _appointmentService = appointmentService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll(CancellationToken cancellationToken)
    {
        var appointments = await _appointmentService.GetAllAppointmentsAsync(cancellationToken);
        return Ok(appointments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AppointmentDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var appointment = await _appointmentService.GetAppointmentByIdAsync(id, cancellationToken);
        if (appointment == null)
            return NotFound();

        return Ok(appointment);
    }

    [HttpGet("customer/{customerId}")]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetByCustomer(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var appointments = await _appointmentService.GetAppointmentsByCustomerAsync(customerId, cancellationToken);
        return Ok(appointments);
    }

    [HttpGet("technician/{technicianId}")]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetByTechnician(
        Guid technicianId,
        [FromQuery] DateTime date,
        CancellationToken cancellationToken)
    {
        var appointments = await _appointmentService.GetAppointmentsByTechnicianAsync(technicianId, date, cancellationToken);
        return Ok(appointments);
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> Create(
        [FromBody] CreateAppointmentDto dto,
        CancellationToken cancellationToken)
    {
        var appointment = await _appointmentService.CreateAppointmentAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<AppointmentDto>> UpdateStatus(
        Guid id,
        [FromBody] UpdateAppointmentStatusDto dto,
        CancellationToken cancellationToken)
    {
        var appointment = await _appointmentService.UpdateAppointmentStatusAsync(id, dto, cancellationToken);
        return Ok(appointment);
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromBody] string? reason,
        CancellationToken cancellationToken)
    {
        await _appointmentService.CancelAppointmentAsync(id, reason, cancellationToken);
        return NoContent();
    }

    [HttpGet("check-availability")]
    public async Task<ActionResult<bool>> CheckAvailability(
        [FromQuery] Guid technicianId,
        [FromQuery] DateTime scheduledDateTime,
        [FromQuery] int durationMinutes,
        CancellationToken cancellationToken)
    {
        var isAvailable = await _appointmentService.IsTimeSlotAvailableAsync(
            technicianId,
            scheduledDateTime,
            durationMinutes,
            cancellationToken);

        return Ok(new { isAvailable });
    }
}
