using System.Collections.Generic;
using System.Threading.Tasks;

namespace EventPlanner.Api.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string toName, string subject, string htmlBody);
        Task SendEventInviteAsync(int eventId, string recipientEmail, string recipientName, IDictionary<string,string> tokens);
        Task SendEventReminderAsync(int eventId, string recipientEmail, string recipientName, IDictionary<string,string> tokens);
    }
}
