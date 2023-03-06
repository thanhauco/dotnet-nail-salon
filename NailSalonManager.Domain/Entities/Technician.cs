namespace NailSalonManager.Domain.Entities;

public class Technician
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Specialties { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime HiredDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Shift> Shifts { get; set; } = new List<Shift>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    
    public string FullName => $"{FirstName} {LastName}";
}

public class Shift
{
    public Guid Id { get; set; }
    public Guid TechnicianId { get; set; }
    public Technician? Technician { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsActive { get; set; } = true;
}
