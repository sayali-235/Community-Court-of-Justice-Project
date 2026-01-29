using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CommunityCourtOfJustice.Infrastructure.Mail
{
    public class EmailTemplateHelper
    {

        private readonly ApplicationDbContext _applicationDbContext;
        public EmailTemplateHelper(ApplicationDbContext applicationDbContext)
        {

            _applicationDbContext = applicationDbContext;
        }
        public async Task<string> GetEmailBodyAsync(string templateName, Dictionary<string, string> placeholders)
        {
            var template = await _applicationDbContext.EmailTemplates
                 .Where(t => t.Name == templateName)
                 .FirstOrDefaultAsync();

            if (template == null)
                throw new Exception($"Email template {templateName} not found");

            var body = template.Body ?? "";
            foreach (var placeholder in placeholders)
            {
                body = body.Replace($"{{{{{placeholder.Key}}}}}", placeholder.Value);

            }
            return body;
        }
        public async Task<string> GetEmailSubjectAsync(string templateName, Dictionary<string, string> placeholders)
        {
            var template = await _applicationDbContext.EmailTemplates       
                .Where(t => t.Name == templateName)
                .FirstOrDefaultAsync();

            if (template == null)
                throw new Exception($"Email template {templateName} not found");
            var subject = template.Subject ?? "";
            foreach (var placeholder in placeholders)
            {
                subject = subject.Replace($"{{{{{placeholder.Key}}}}}", placeholder.Value);
            }
            return subject;
        }
    }
}
