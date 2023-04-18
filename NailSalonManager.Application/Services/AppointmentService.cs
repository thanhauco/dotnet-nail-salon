using Microsoft.EntityFrameworkCore;
using NailSalonManager.Application.DTOs;
using NailSalonManager.Application.Exceptions;
using NailSalonManager.Application.Interfaces;
using NailSalonManager.Domain.Entities;
using NailSalonManager.Domain.Events;
using NailSalonManager.Domain.Interfaces;
using NailSalonManager.Infrastructure.Data;

namespace NailSalonManager.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly NailSalonDbContext _context;
    private readonly IRepository<Appointment> _appointmentRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<Technician> _technicianRepository;
    private readonly IRepository<Service> _serviceRepository;

    public AppointmentService(
        NailSalonDbContext context,
        IRepository<Appointment> appointmentRepository,
        IRepository<Customer> customerRepository,
        IRepository<Technician> technicianRepository,
        IRepository<Service> serviceRepository)
    {
        _context = context;
        _appointmentRepository = appointmentRepository;
        _customerRepository = customerRepository;
        _technicianRepository = technicianRepository;
        _serviceRepository = serviceRepository;
    }

    public async Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync(CancellationToken cancellationToken = default)
    {
        var appointments = await _context.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Technician)
            .Include(a => a.Service)
            .OrderByDescending(a => a.ScheduledDateTime)
            .ToListAsync(cancellationToken);

        return appointments.Select(MapToDto);
    }

    public async Task<AppointmentDto?> GetAppointmentByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Technician)
            .Include(a => a.Service)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        return appointment == null ? null : MapToDto(appointment);
    }

    public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var appointments = await _context.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Technician)
            .Include(a => a.Service)
            .Where(a => a.CustomerId == customerId)
            .OrderByDescending(a => a.ScheduledDateTime)
            .ToListAsync(cancellationToken);

        return appointments.Select(MapToDto);
    }

    public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByTechnicianAsync(Guid technicianId, DateTime date, CancellationToken cancellationToken = default)
    {
        var startDate = date.Date;
        var endDate = startDate.AddDays(1);

        var appointments = await _context.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Technician)
            .Include(a => a.Service)
            .Where(a => a.TechnicianId == technicianId 
                && a.ScheduledDateTime >= startDate 
                && a.ScheduledDateTime < endDate)
            .OrderBy(a => a.ScheduledDateTime)
            .ToListAsync(cancellationToken);

        return appointments.Select(MapToDto);
    }

    public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto, CancellationToken cancellationToken = default)
    {
        // Validate entities exist
        var customer = await _customerRepository.GetByIdAsync(dto.CustomerId, cancellationToken);
        if (customer == null)
            throw new NotFoundException(nameof(Customer), dto.CustomerId);

        var technician = await _technicianRepository.GetByIdAsync(dto.TechnicianId, cancellationToken);
        if (technician == null)
            throw new NotFoundException(nameof(Technician), dto.TechnicianId);

        var service = await _serviceRepository.GetByIdAsync(dto.ServiceId, cancellationToken);
        if (service == null)
            throw new NotFoundException(nameof(Service), dto.ServiceId);

        // Check availability
        var isAvailable = await IsTimeSlotAvailableAsync(dto.TechnicianId, dto.ScheduledDateTime, service.DurationMinutes, cancellationToken);
        if (!isAvailable)
            throw new BusinessRuleException("The selected time slot is not available");

        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            CustomerId = dto.CustomerId,
            TechnicianId = dto.TechnicianId,
            ServiceId = dto.ServiceId,
            ScheduledDateTime = dto.ScheduledDateTime,
            DurationMinutes = service.DurationMinutes,
            Price = service.Price,
            Status = AppointmentStatus.Pending,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await _appointmentRepository.AddAsync(appointment, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Raise domain event
        // var appointmentCreatedEvent = new AppointmentCreatedEvent(appointment);

        return await GetAppointmentByIdAsync(appointment.Id, cancellationToken)
            ?? throw new Exception("Failed to retrieve created appointment");
    }

    public async Task<AppointmentDto> UpdateAppointmentStatusAsync(Guid id, UpdateAppointmentStatusDto dto, CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id, cancellationToken);
        if (appointment == null)
            throw new NotFoundException(nameof(Appointment), id);

        appointment.Status = dto.Status;
        appointment.Notes = dto.Notes ?? appointment.Notes;

        await _appointmentRepository.UpdateAsync(appointment, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetAppointmentByIdAsync(id, cancellationToken)
            ?? throw new Exception("Failed to retrieve updated appointment");
    }

    public async Task CancelAppointmentAsync(Guid id, string? reason, CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id, cancellationToken);
        if (appointment == null)
            throw new NotFoundException(nameof(Appointment), id);

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.Notes = reason ?? appointment.Notes;

        await _appointmentRepository.UpdateAsync(appointment, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Raise domain event
        // var appointmentCancelledEvent = new AppointmentCancelledEvent(id, appointment.CustomerId, reason);
    }

    public async Task<bool> IsTimeSlotAvailableAsync(Guid technicianId, DateTime scheduledDateTime, int durationMinutes, CancellationToken cancellationToken = default)
    {
        var endDateTime = scheduledDateTime.AddMinutes(durationMinutes);

        var conflictingAppointments = await _context.Appointments
            .Where(a => a.TechnicianId == technicianId
                && a.Status != AppointmentStatus.Cancelled
                && a.Status != AppointmentStatus.NoShow
                && ((a.ScheduledDateTime < endDateTime && a.ScheduledDateTime.AddMinutes(a.DurationMinutes) > scheduledDateTime)))
            .AnyAsync(cancellationToken);

        return !conflictingAppointments;
    }

    private static AppointmentDto MapToDto(Appointment appointment)
    {
        return new AppointmentDto(
            appointment.Id,
            appointment.CustomerId,
            appointment.Customer?.FullName ?? string.Empty,
            appointment.TechnicianId,
            appointment.Technician?.FullName ?? string.Empty,
            appointment.ServiceId,
            appointment.Service?.Name ?? string.Empty,
            appointment.ScheduledDateTime,
            appointment.DurationMinutes,
            appointment.Price,
            appointment.Status,
            appointment.Notes
        );
    }
}
