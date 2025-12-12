using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using EventPlanner.Api.Services.TemplateHelpers;

namespace EventPlanner.Api.Services.Email
{
    public class EmailService : EventPlanner.Api.Services.Interfaces.IEmailService
    {
        private readonly IConfiguration _config;
        private readonly TemplateRenderer _renderer;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public EmailService(IConfiguration config, TemplateRenderer renderer)
        {
            _config = config;
            _renderer = renderer;
            _fromEmail = _config["Smtp:FromEmail"];
            _fromName = _config["Smtp:FromName"] ?? "Event Planner";
        }

        public async Task SendEmailAsync(string toEmail, string toName, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_fromName, _fromEmail));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = htmlBody };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            var host = _config["Smtp:Host"];
            var port = int.Parse(_config["Smtp:Port"] ?? "587");
            var user = _config["Smtp:User"];
            var pass = _config["Smtp:Password"];

            await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            if (!string.IsNullOrWhiteSpace(user))
            {
                await client.AuthenticateAsync(user, pass);
            }
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public async Task SendEventInviteAsync(int eventId, string recipientEmail, string recipientName, IDictionary<string,string> tokens)
        {
            Console.WriteLine($"[EMAIL SERVICE] Sending invite to {recipientEmail} for event {eventId}");
            try
            {
                var html = await _renderer.RenderAsync("EventInviteTemplate.html", tokens);
                var subject = $"Invitation: {(tokens.TryGetValue("EventTitle", out var title) ? title : "Event")}";
                await SendEmailAsync(recipientEmail, recipientName, subject, html);
                Console.WriteLine($"[EMAIL SERVICE] Successfully sent email to {recipientEmail}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EMAIL SERVICE] Failed to send email: {ex.Message}");
            }
        }

        public async Task SendEventReminderAsync(int eventId, string recipientEmail, string recipientName, IDictionary<string,string> tokens)
        {
            var html = await _renderer.RenderAsync("EventInviteTemplate.html", tokens);
            var subject = $"Reminder: {(tokens.TryGetValue("EventTitle", out var title) ? title : "Event")}";
            await SendEmailAsync(recipientEmail, recipientName, subject, html);
        }
    }
}