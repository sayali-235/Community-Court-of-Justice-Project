using CommunityCourtOfJustice.Application.Contracts.Infrastructure;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Infrastructure.Mail
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly EmailTemplateHelper _emailTemplateHelper;
        public EmailService(IConfiguration configuration,EmailTemplateHelper emailTemplateHelper)
        {
            _configuration = configuration;
            _emailTemplateHelper = emailTemplateHelper;
        }

        public async Task SendAsync(string to, string subject, string body)
        {
            var smtpHost = _configuration["SmtpSettings:Host"];
            var smtpPort = int.Parse(_configuration["SmtpSettings:Port"]);
            var smtpUser = _configuration["SmtpSettings:Username"];
            var smtpPass = _configuration["SmtpSettings:Password"];
            var fromEmail = _configuration["SmtpSettings:From"];

            using var client = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(smtpUser, smtpPass),
                EnableSsl = true
            };

            var mailMessage = new MailMessage(fromEmail, to, subject, body)
            {
                IsBodyHtml = true
            };

            await client.SendMailAsync(mailMessage);
        }

        public async  Task SendTemplatedEmailAsync(string to,  string templateName, Dictionary<string, string> placeholders)
        {
            var subject = await _emailTemplateHelper.GetEmailSubjectAsync(templateName, placeholders);
            var body =await _emailTemplateHelper.GetEmailBodyAsync(templateName, placeholders);
            await SendAsync(to, subject, body);
        }

        public async Task SendCustomAsync(string from, string to, string subject, string body, string smtpHost, int smtpPort, string smtpUser, string smtpPass)
        {
            using var client = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(smtpUser, smtpPass),
                EnableSsl = true
            };

            var mailMessage = new MailMessage(from, to, subject, body)
            {
                IsBodyHtml = true
            };

            await client.SendMailAsync(mailMessage);
        }

    }
}
