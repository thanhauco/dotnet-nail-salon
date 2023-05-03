namespace NailSalonManager.Application.Services;

public interface IEmailService
{
    Task SendAppointmentConfirmationAsync(string email, AppointmentEmailData data);
    Task SendAppointmentReminderAsync(string email, AppointmentEmailData data);
    Task SendAppointmentCancellationAsync(string email, AppointmentEmailData data);
    Task SendWelcomeEmailAsync(string email, string customerName);
}

public class AppointmentEmailData
{
    public string CustomerName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string TechnicianName { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public string Duration { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly string _fromEmail = "noreply@nailsalon.com";
    private readonly string _fromName = "Nail Salon Manager";

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public async Task SendAppointmentConfirmationAsync(string email, AppointmentEmailData data)
    {
        var subject = "Appointment Confirmation";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #4f46e5;'>Appointment Confirmed! 💅</h2>
                    <p>Hi {data.CustomerName},</p>
                    <p>Your appointment has been confirmed. Here are the details:</p>
                    
                    <div style='background: #f3f4f6; padding: 20px; border-radius: 8px; margin: 20px 0;'>
                        <p><strong>Service:</strong> {data.ServiceName}</p>
                        <p><strong>Technician:</strong> {data.TechnicianName}</p>
                        <p><strong>Date & Time:</strong> {data.AppointmentDate:MMMM dd, yyyy 'at' h:mm tt}</p>
                        <p><strong>Duration:</strong> {data.Duration}</p>
                        <p><strong>Price:</strong> ${data.Price:F2}</p>
                    </div>
                    
                    <p>We look forward to seeing you!</p>
                    <p>If you need to reschedule or cancel, please contact us at least 24 hours in advance.</p>
                    
                    <p style='margin-top: 30px; color: #6b7280; font-size: 12px;'>
                        Best regards,<br/>
                        Nail Salon Manager Team
                    </p>
                </div>
            </body>
            </html>
        ";

        await SendEmailAsync(email, subject, body);
    }

    public async Task SendAppointmentReminderAsync(string email, AppointmentEmailData data)
    {
        var subject = "Appointment Reminder - Tomorrow!";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #4f46e5;'>Appointment Reminder ⏰</h2>
                    <p>Hi {data.CustomerName},</p>
                    <p>This is a friendly reminder about your upcoming appointment tomorrow:</p>
                    
                    <div style='background: #fef3c7; padding: 20px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #f59e0b;'>
                        <p><strong>Service:</strong> {data.ServiceName}</p>
                        <p><strong>Technician:</strong> {data.TechnicianName}</p>
                        <p><strong>Date & Time:</strong> {data.AppointmentDate:MMMM dd, yyyy 'at' h:mm tt}</p>
                    </div>
                    
                    <p>Please arrive 5-10 minutes early. We can't wait to see you!</p>
                    
                    <p style='margin-top: 30px; color: #6b7280; font-size: 12px;'>
                        Best regards,<br/>
                        Nail Salon Manager Team
                    </p>
                </div>
            </body>
            </html>
        ";

        await SendEmailAsync(email, subject, body);
    }

    public async Task SendAppointmentCancellationAsync(string email, AppointmentEmailData data)
    {
        var subject = "Appointment Cancelled";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #ef4444;'>Appointment Cancelled</h2>
                    <p>Hi {data.CustomerName},</p>
                    <p>Your appointment has been cancelled:</p>
                    
                    <div style='background: #fee2e2; padding: 20px; border-radius: 8px; margin: 20px 0; border-left: 4px solid #ef4444;'>
                        <p><strong>Service:</strong> {data.ServiceName}</p>
                        <p><strong>Date & Time:</strong> {data.AppointmentDate:MMMM dd, yyyy 'at' h:mm tt}</p>
                    </div>
                    
                    <p>We hope to see you again soon! Feel free to book another appointment anytime.</p>
                    
                    <p style='margin-top: 30px; color: #6b7280; font-size: 12px;'>
                        Best regards,<br/>
                        Nail Salon Manager Team
                    </p>
                </div>
            </body>
            </html>
        ";

        await SendEmailAsync(email, subject, body);
    }

    public async Task SendWelcomeEmailAsync(string email, string customerName)
    {
        var subject = "Welcome to Nail Salon Manager! 🎉";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #4f46e5;'>Welcome! 🎉</h2>
                    <p>Hi {customerName},</p>
                    <p>Thank you for joining Nail Salon Manager! We're excited to have you.</p>
                    
                    <div style='background: #dbeafe; padding: 20px; border-radius: 8px; margin: 20px 0;'>
                        <h3>What's Next?</h3>
                        <ul>
                            <li>Browse our services</li>
                            <li>Book your first appointment</li>
                            <li>Earn loyalty points with every visit</li>
                            <li>Shop our exclusive products</li>
                        </ul>
                    </div>
                    
                    <p>We look forward to pampering you!</p>
                    
                    <p style='margin-top: 30px; color: #6b7280; font-size: 12px;'>
                        Best regards,<br/>
                        Nail Salon Manager Team
                    </p>
                </div>
            </body>
            </html>
        ";

        await SendEmailAsync(email, subject, body);
    }

    private async Task SendEmailAsync(string to, string subject, string body)
    {
        // In production, integrate with SendGrid, AWS SES, or SMTP
        _logger.LogInformation("Sending email to {Email} with subject: {Subject}", to, subject);
        
        // Simulate email sending
        await Task.Delay(100);
        
        _logger.LogInformation("Email sent successfully to {Email}", to);
    }
}
