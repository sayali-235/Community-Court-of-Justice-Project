using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Features.EmailTemp.Query;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IEmailTemplateRepository
    {
        Task<EmailTemplate> UpdateEmailTemplateAsync(EmailTemplate emailTemplate);
        Task<EmailTemplate> GetEmailTemplateByIdAsync(int emailTemplateId);

        Task<IEnumerable<EmailTemplate>> GetAllTempatesAsync(GetAllEmailTemplatesQuery request);


    }
}
