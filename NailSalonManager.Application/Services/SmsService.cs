namespace NailSalonManager.Application.Services;

public interface ISmsService
{
    Task SendAppointmentReminderSmsAsync(string phoneNumber, string customerName, DateTime appointmentDate);
    Task SendAppointmentConfirmationSmsAsync(string phoneNumber, string customerName, DateTime appointmentDate);
}

public class SmsService : ISmsService
{
    private readonly ILogger<SmsService> _logger;

    public SmsService(ILogger<SmsService> logger)
    {
        _logger = logger;
    }

    public async Task SendAppointmentReminderSmsAsync(string phoneNumber, string customerName, DateTime appointmentDate)
    {
        var message = $"Hi {customerName}! Reminder: You have an appointment tomorrow at {appointmentDate:h:mm tt}. See you soon! - Nail Salon Manager";
        
        await SendSmsAsync(phoneNumber, message);
    }

    public async Task SendAppointmentConfirmationSmsAsync(string phoneNumber, string customerName, DateTime appointmentDate)
    {
        var message = $"Hi {customerName}! Your appointment is confirmed for {appointmentDate:MMM dd 'at' h:mm tt}. Reply CANCEL to cancel. - Nail Salon Manager";
        
        await SendSmsAsync(phoneNumber, message);
    }

    private async Task SendSmsAsync(string phoneNumber, string message)
    {
        // In production, integrate with Twilio or similar SMS service
        _logger.LogInformation("Sending SMS to {PhoneNumber}: {Message}", phoneNumber, message);
        
        // Simulate SMS sending
        await Task.Delay(50);
        
        _logger.LogInformation("SMS sent successfully to {PhoneNumber}", phoneNumber);
    }
}
