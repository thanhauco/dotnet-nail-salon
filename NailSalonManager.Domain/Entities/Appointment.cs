namespace NailSalonManager.Domain.Entities;

public enum AppointmentStatus
{
    Pending,
    Reserved,
    Confirmed,
    InProgress,
    Completed,
    Cancelled,
    NoShow
}

public class Appointment
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }
    
    public Guid TechnicianId { get; set; }
    public Technician? Technician { get; set; }
    
    public Guid ServiceId { get; set; }
    public Service? Service { get; set; }
    
    public DateTime ScheduledDateTime { get; set; }
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }
    
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    public DateTime EndDateTime => ScheduledDateTime.AddMinutes(DurationMinutes);
}
