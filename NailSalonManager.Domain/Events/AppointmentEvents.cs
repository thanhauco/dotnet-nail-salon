using NailSalonManager.Domain.Entities;

namespace NailSalonManager.Domain.Events;

public class AppointmentCreatedEvent : DomainEvent
{
    public Guid AppointmentId { get; }
    public Guid CustomerId { get; }
    public Guid TechnicianId { get; }
    public Guid ServiceId { get; }
    public DateTime ScheduledDateTime { get; }
    public decimal Price { get; }

    public AppointmentCreatedEvent(Appointment appointment)
    {
        AppointmentId = appointment.Id;
        CustomerId = appointment.CustomerId;
        TechnicianId = appointment.TechnicianId;
        ServiceId = appointment.ServiceId;
        ScheduledDateTime = appointment.ScheduledDateTime;
        Price = appointment.Price;
    }
}

public class AppointmentConfirmedEvent : DomainEvent
{
    public Guid AppointmentId { get; }
    public Guid CustomerId { get; }
    public DateTime ConfirmedAt { get; }

    public AppointmentConfirmedEvent(Guid appointmentId, Guid customerId)
    {
        AppointmentId = appointmentId;
        CustomerId = customerId;
        ConfirmedAt = DateTime.UtcNow;
    }
}

public class AppointmentCancelledEvent : DomainEvent
{
    public Guid AppointmentId { get; }
    public Guid CustomerId { get; }
    public string? Reason { get; }
    public DateTime CancelledAt { get; }

    public AppointmentCancelledEvent(Guid appointmentId, Guid customerId, string? reason = null)
    {
        AppointmentId = appointmentId;
        CustomerId = customerId;
        Reason = reason;
        CancelledAt = DateTime.UtcNow;
    }
}
