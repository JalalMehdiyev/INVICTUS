using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Invictus.Application.Abstractions.Services;

namespace Invictus.Application.Implementations.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var emailSettings = _config.GetSection("EmailSettings");
            var senderEmail = emailSettings["SenderEmail"];
            var appPassword = emailSettings["AppPassword"];

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(emailSettings["SenderName"], senderEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;

            // Məktubun formatını HTML olaraq təyin edirik
            var bodyBuilder = new BodyBuilder { HtmlBody = body };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new MailKit.Net.Smtp.SmtpClient();

            // Gmail SMTP serverinə qoşuluruq
            await client.ConnectAsync(emailSettings["SmtpHost"], int.Parse(emailSettings["SmtpPort"]), SecureSocketOptions.StartTls);

            // Hesaba giriş edirik (16 simvolluq şifrə ilə)
            await client.AuthenticateAsync(senderEmail, appPassword);

            // Məktubu göndəririk və çıxış edirik
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
