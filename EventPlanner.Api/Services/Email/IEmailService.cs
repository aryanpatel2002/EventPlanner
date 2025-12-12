using System.Threading.Tasks;

namespace EventPlanner.Api.Services.Email
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string toName, string subject, string htmlBody);
        Task SendEventInviteAsync(int eventId, string recipientEmail, string recipientName, object model);
        Task SendEventReminderAsync(int eventId, string recipientEmail, string recipientName, object model);
    }
}
