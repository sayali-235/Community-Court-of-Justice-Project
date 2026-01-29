using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Query.GetAllContactInfo;
using CommunityCourtOfJustice.Application.Features.Footer.Legals.Query.GetAllLegal;
using CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Query.GetAllQuickLinks;
using CommunityCourtOfJustice.Application.Features.Footer.Tenders.Query.GetAllTenders;
using CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Query.GetAllVacancy;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IFooterRepository
    {
        //contact Info
        Task<IEnumerable<ContactInfoDto>> GetAllContactInfoAsync(GetAllContactInfoQuery request, CancellationToken cancellationToken);
        Task<ContactInfo> GetContactInfoByIdAsync(int contactInfoId);
        Task<ContactInfo> AddContactInfoAsync(ContactInfo contactInfo);
        Task<ContactInfo> UpdateContactInfoAsync(ContactInfo contactInfo);
        Task<bool> DeleteContactInfoAsync(ContactInfo contactInfo);


        //quick link
        Task<IEnumerable<QuickLinkDto>> GetQuickLinksAsync(GetAllQuickLinksQuery request, CancellationToken cancellationToken);
        Task<QuickLink> AddQuickLinksAsync(QuickLink quickLink);
        Task<QuickLink> UpdateQuickLinkAsync(QuickLink quickLink);
        Task<bool> DeleteQuickLinkAsync(QuickLink quickLink);
        Task<QuickLink> GetQuickLinkByIdAsync(int quickLinkId);


        //opportunity
        //Vacancy
        Task<IEnumerable<VacancyDto>> GetAllVacancies(GetAllVacancyQuery request, CancellationToken cancellationToken);
        Task<Vacancy> GetVacancyById(int vacancyId);
        Task<Vacancy> AddVacancy(Vacancy vacancy);
        Task<Vacancy> UpdateVacancy(Vacancy vacancy);
        Task<bool> DeleteVacancy(Vacancy vacancy);
        //tenders
        Task<IEnumerable<TendersDto>> GetAllTendersAsync(GetAllTendersQuery request, CancellationToken cancellationToken);
        Task<Tender> GetTenderByIdAsync(int tenderId);
        Task<Tender> AddTenderAsync(Tender tender);
        Task<Tender> UpdateTenderAsync(Tender tender);
        Task<bool> DeleteTenderAsync(Tender tender);

        //Legal
        Task<IEnumerable<LegalDto>> GetAllLegalAsync(GetAllLegalQuery request, CancellationToken cancellationToken);
        Task<Legal> GetLegalByIdAsync(int tenderId);
        Task<Legal> AddLegalAsync(Legal legal);
        Task<Legal> UpdateLegalAsync(Legal legal);
        Task<bool> DeleteLegalAsync(Legal legal);
    }
}
