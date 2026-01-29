using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Contracts.Infrastructure
{
    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string body);
        Task SendTemplatedEmailAsync(string to, string templateName,Dictionary<string,string> placeholders);
        Task SendCustomAsync(string from, string to, string subject, string body, string smtpHost, int smtpPort, string smtpUser, string smtpPass);

    }
}
