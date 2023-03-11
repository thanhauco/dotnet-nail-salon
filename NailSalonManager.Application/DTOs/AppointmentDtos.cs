using NailSalonManager.Domain.Entities;

namespace NailSalonManager.Application.DTOs;

public record AppointmentDto(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    Guid TechnicianId,
    string TechnicianName,
    Guid ServiceId,
    string ServiceName,
    DateTime ScheduledDateTime,
    int DurationMinutes,
    decimal Price,
    AppointmentStatus Status,
    string? Notes
);

public record CreateAppointmentDto(
    Guid CustomerId,
    Guid TechnicianId,
    Guid ServiceId,
    DateTime ScheduledDateTime,
    string? Notes
);

public record UpdateAppointmentStatusDto(
    AppointmentStatus Status,
    string? Notes
);
