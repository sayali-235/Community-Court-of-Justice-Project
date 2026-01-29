using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.EmailTemp.Query;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class EmailTemplateRepository : IEmailTemplateRepository
    {
        readonly ApplicationDbContext _applicationDbContext;
        public EmailTemplateRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }
        public async Task<EmailTemplate> UpdateEmailTemplateAsync(EmailTemplate emailTemplate)
        {
            _applicationDbContext.EmailTemplates.Update(emailTemplate);
            await _applicationDbContext.SaveChangesAsync();
            return emailTemplate;
        }

        public async Task<EmailTemplate> GetEmailTemplateByIdAsync(int emailTemplateId)
        {
            return await _applicationDbContext.EmailTemplates.Where(v => v.IsDeleted == false && v.Id == emailTemplateId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<EmailTemplate>> GetAllTempatesAsync(GetAllEmailTemplatesQuery request)
        {

            var baseQuery = _applicationDbContext.EmailTemplates
                .Where(c => c.IsDeleted == false && (c.Id == 4 || c.Id == 9))
                .OrderByDescending(c => c.CreatedAt).AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<EmailTemplate, GetAllEmailTemplatesQuery>(baseQuery, request);

            return await query.ToListAsync();
        }
    }
}
