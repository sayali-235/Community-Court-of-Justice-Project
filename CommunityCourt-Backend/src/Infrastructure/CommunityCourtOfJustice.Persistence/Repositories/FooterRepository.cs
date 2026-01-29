using System.Threading;
using Azure.Core;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using CommunityCourtOfJustice.Application.Dtos.LanguagesDto;
using CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Query.GetAllContactInfo;
using CommunityCourtOfJustice.Application.Features.Footer.Legals.Query.GetAllLegal;
using CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Query.GetAllQuickLinks;
using CommunityCourtOfJustice.Application.Features.Footer.Tenders.Query.GetAllTenders;
using CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Query.GetAllVacancy;
using CommunityCourtOfJustice.Application.Features.Header.Query.GetHeader;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class FooterRepository : IFooterRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        readonly ILoggedInUserService _loggedInUserService;
        public FooterRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }

        //ContactInfo
        public async Task<ContactInfo> AddContactInfoAsync(ContactInfo contactInfo)
        {
            contactInfo.CreatedBy = int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.ContactInfos.AddAsync(contactInfo);
            await _applicationDbContext.SaveChangesAsync();
            return contactInfo;
        }

        public async Task<bool> DeleteContactInfoAsync(ContactInfo contactInfo)
        {
            contactInfo.DeletedBy = int.Parse(_loggedInUserService.UserId);
            contactInfo.DeletedAt = DateTime.UtcNow;
            contactInfo.IsDeleted = true;
            _applicationDbContext.ContactInfos.Update(contactInfo);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<ContactInfoDto>> GetAllContactInfoAsync(GetAllContactInfoQuery request, CancellationToken cancellationToken)
        {
            //return await _applicationDbContext.ContactInfos.Where(c => c.IsDeleted == false).ToListAsync();

            var baseQuery = _applicationDbContext
                .ContactInfos.Where(x => !x.IsDeleted)
                .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<
                ContactInfo,
                GetAllContactInfoQuery
            >(baseQuery, request);

            //return await query.ToListAsync(cancellationToken);
            //    "contactInfoId": 1,
            //"title": "The Community Court of Justice, ECOWAS is located at:",
            //"address": "Plot 1164, Joseph Gomwalk Street, Gudu District\nAbuja, Nigeria.",
            //"email": "",
            //"websiteLink": null,
            //"languageId": 1

            return await query.Select(x => new ContactInfoDto
            {
                ContactInfoId = x.ContactInfoId,
                Title = x.Title,
                LanguageId = x.Language.Id, // Assuming LanguageId is the correct property
                Email = x.Email,
                WebsiteLink = x.WebsiteLink,
                Address = x.Address,
                Language = new LanguageDto { Id = x.Language.Id, Name = x.Language.Name },
            })
            .ToListAsync(cancellationToken);
        }

        public async Task<ContactInfo> GetContactInfoByIdAsync(int contactInfoId)
        {
            return await _applicationDbContext.ContactInfos.FindAsync(contactInfoId);
        }


        public async Task<ContactInfo> UpdateContactInfoAsync(ContactInfo contactInfo)
        {
            contactInfo.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            contactInfo.UpdatedAt = DateTime.UtcNow;
            _applicationDbContext.ContactInfos.Update(contactInfo);
            await _applicationDbContext.SaveChangesAsync();
            return contactInfo;
        }


        //Vacancy
        public async Task<IEnumerable<VacancyDto>> GetAllVacancies(GetAllVacancyQuery request, CancellationToken cancellationToken)
        {
            // return await _applicationDbContext.Vacancies.Where(v => v.IsDeleted == false).ToListAsync();
            var baseQuery = _applicationDbContext
                .Vacancies.Where(x => !x.IsDeleted)
                .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<
                Vacancy,
                GetAllVacancyQuery
            >(baseQuery, request);

            return await query.Select(x => new VacancyDto
            {
                VacancyId = x.VacancyId,
                Title = x.Title,
                LanguageId = x.Language.Id, // Assuming LanguageId is the correct property
                Content = x.Content,
                Details = x.Details,
                ImageUrl = x.ImageUrl,
                Language = new LanguageDto { Id = x.Language.Id, Name = x.Language.Name },
            })
            .ToListAsync(cancellationToken);
        }
        public async Task<Vacancy> GetVacancyById(int vacancyId)
        {
            return await _applicationDbContext.Vacancies.Where(v => v.IsDeleted == false && v.VacancyId == vacancyId).FirstOrDefaultAsync();
        }
        public async Task<Vacancy> AddVacancy(Vacancy vacancy)
        {
            vacancy.CreatedBy = int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.Vacancies.AddAsync(vacancy);
            await _applicationDbContext.SaveChangesAsync();
            return vacancy;
        }
        public async Task<Vacancy> UpdateVacancy(Vacancy vacancy)
        {
            vacancy.UpdatedAt = DateTime.UtcNow;
            vacancy.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.Vacancies.Update(vacancy);
            await _applicationDbContext.SaveChangesAsync();
            return vacancy;
        }
        public async Task<bool> DeleteVacancy(Vacancy vacancy)
        {
            vacancy.DeletedBy = int.Parse(_loggedInUserService.UserId);
            vacancy.IsDeleted = true;
            vacancy.DeletedAt = DateTime.UtcNow;
            _applicationDbContext.Vacancies.Update(vacancy);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }

        //Quick Links
        public async Task<QuickLink> AddQuickLinksAsync(QuickLink quickLink)
        {
            quickLink.CreatedBy = int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.QuickLinks.AddAsync(quickLink);
            await _applicationDbContext.SaveChangesAsync();
            return quickLink;
        }
        public async Task<IEnumerable<QuickLinkDto>> GetQuickLinksAsync(GetAllQuickLinksQuery request, CancellationToken cancellationToken)
        {
            // return await _applicationDbContext.QuickLinks.Where(c => c.IsDeleted == false).ToListAsync();

            var baseQuery = _applicationDbContext
                .QuickLinks.Where(x => !x.IsDeleted)
                .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<
                QuickLink,
                GetAllQuickLinksQuery
            >(baseQuery, request);

            return await query.Select(x => new QuickLinkDto
            {
                QuickLinkId = x.QuickLinkId,
                Title = x.Title,
                LanguageId = x.Language.Id,
                Url = x.Url,
                Language = new LanguageDto { Id = x.Language.Id, Name = x.Language.Name },
            })
            .ToListAsync(cancellationToken);
        }

        public async Task<QuickLink> UpdateQuickLinkAsync(QuickLink quickLink)
        {
            quickLink.UpdatedAt = DateTime.UtcNow;
            quickLink.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.QuickLinks.Update(quickLink);
            await _applicationDbContext.SaveChangesAsync();
            return quickLink;
        }
        public async Task<bool> DeleteQuickLinkAsync(QuickLink quickLink)
        {
            quickLink.DeletedAt = DateTime.UtcNow;
            quickLink.DeletedBy = int.Parse(_loggedInUserService.UserId);
            quickLink.IsDeleted = true;
            _applicationDbContext.QuickLinks.Update(quickLink);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }
        public async Task<QuickLink> GetQuickLinkByIdAsync(int quickLinkId)
        {
            return await _applicationDbContext.QuickLinks.Where(v => v.IsDeleted == false && v.QuickLinkId == quickLinkId).FirstOrDefaultAsync();
        }
        //Tenders
        public async Task<IEnumerable<TendersDto>> GetAllTendersAsync(GetAllTendersQuery request, CancellationToken cancellationToken)
        {
            // return await _applicationDbContext.Tenders.Where(t => t.IsDeleted == false).ToListAsync();

            var baseQuery = _applicationDbContext
                .Tenders.Where(x => !x.IsDeleted)
                .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<
                Tender,
                GetAllTendersQuery
            >(baseQuery, request);

            return await query.Select(x => new TendersDto
            {
                TenderId = x.TenderId,
                Title = x.Title,
                LanguageId = x.Language.Id,
                Content = x.Content,
                Details = x.Details,
                PdfLink = x.PdfLink,
                DatePosted = x.DatePosted,
                IssueDate = x.IssueDate,
                SubmissionDate = x.SubmissionDate,
                ImageUrl = x.ImageUrl,
                Language = new LanguageDto { Id = x.Language.Id, Name = x.Language.Name },
            })
            .ToListAsync(cancellationToken);
        }

        public async Task<Tender> GetTenderByIdAsync(int tenderId)
        {
            return await _applicationDbContext.Tenders.Where(t => t.IsDeleted == false && t.TenderId == tenderId).FirstOrDefaultAsync();
        }

        public async Task<Tender> AddTenderAsync(Tender tender)
        {
            tender.CreatedBy = int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.Tenders.AddAsync(tender);
            await _applicationDbContext.SaveChangesAsync();
            return tender;
        }

        public async Task<Tender> UpdateTenderAsync(Tender tender)
        {
            tender.UpdatedAt = DateTime.UtcNow;
            tender.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.Tenders.Update(tender);
            await _applicationDbContext.SaveChangesAsync();
            return tender;
        }

        public async Task<bool> DeleteTenderAsync(Tender tender)
        {
            tender.DeletedAt = DateTime.UtcNow;
            tender.DeletedBy = int.Parse(_loggedInUserService.UserId);
            tender.IsDeleted = true;
            _applicationDbContext.Tenders.Update(tender);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }

        // Legal
        public async Task<IEnumerable<LegalDto>> GetAllLegalAsync(GetAllLegalQuery request, CancellationToken cancellationToken)
        {
            // return await _applicationDbContext.Legals.Where(l => l.IsDeleted == false).ToListAsync();

            var baseQuery = _applicationDbContext
                .Legals.Where(x => !x.IsDeleted)
                .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<
                Legal,
                GetAllLegalQuery
            >(baseQuery, request);

            return await query.Select(x => new LegalDto
            {
                LegalId = x.LegalId,
                Title = x.Title,
                LanguageId = x.Language.Id,
                Url = x.Url,
                Language = new LanguageDto { Id = x.Language.Id, Name = x.Language.Name },
            })
            .ToListAsync(cancellationToken);
        }

        public async Task<Legal> AddLegalAsync(Legal legal)
        {
            legal.CreatedBy = int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.Legals.AddAsync(legal);
            await _applicationDbContext.SaveChangesAsync();
            return legal;
        }

        public async Task<Legal> UpdateLegalAsync(Legal legal)
        {
            legal.UpdatedAt = DateTime.UtcNow;
            legal.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.Legals.Update(legal);
            await _applicationDbContext.SaveChangesAsync();
            return legal;
        }

        public async Task<bool> DeleteLegalAsync(Legal legal)
        {
            legal.DeletedAt = DateTime.UtcNow;
            legal.DeletedBy = int.Parse(_loggedInUserService.UserId);
            legal.IsDeleted = true;
            _applicationDbContext.Legals.Update(legal);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }

        public async Task<Legal> GetLegalByIdAsync(int legalId)
        {
            return await _applicationDbContext.Legals.Where(l => l.IsDeleted == false && l.LegalId == legalId).FirstOrDefaultAsync();
        }

    }
}

