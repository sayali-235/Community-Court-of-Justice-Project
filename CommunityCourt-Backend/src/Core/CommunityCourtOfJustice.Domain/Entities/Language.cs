using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class Language
    {
        public int Id { get; set; }

        public string Code { get; set; } = null!;

        public string Name { get; set; } = null!;

        public virtual ICollection<AboutUsContent> AboutUsContents { get; set; } = new List<AboutUsContent>();

        public virtual ICollection<Banner> Banners { get; set; } = new List<Banner>();

        public virtual ICollection<CauseOrganogram> CauseOrganograms { get; set; } = new List<CauseOrganogram>();

        public virtual ICollection<ContactInfo> ContactInfos { get; set; } = new List<ContactInfo>();

        public virtual ICollection<CourtInformation> CourtInformations { get; set; } = new List<CourtInformation>();

        public virtual ICollection<Event> Events { get; set; } = new List<Event>();

        public virtual ICollection<Judge> Judges { get; set; } = new List<Judge>();

        public virtual ICollection<LegalResource> LegalResources { get; set; } = new List<LegalResource>();

        public virtual ICollection<Legal> Legals { get; set; } = new List<Legal>();

        public virtual ICollection<Medium> Media { get; set; } = new List<Medium>();
        public virtual ICollection<Menu> Menus { get; set; } = new List<Menu>();
        public virtual ICollection<Multimedium> Multimedia { get; set; } = new List<Multimedium>();

        public virtual ICollection<NewsAndUpdate> NewsAndUpdates { get; set; } = new List<NewsAndUpdate>();

        public virtual ICollection<NoticeRegistration> NoticeRegistrations { get; set; } = new List<NoticeRegistration>();
        public virtual ICollection<Publication> Publications { get; set; } = new List<Publication>();

        public virtual ICollection<QuickLink> QuickLinks { get; set; } = new List<QuickLink>();

        public virtual ICollection<StructureContent> StructureContents { get; set; } = new List<StructureContent>();

        public virtual ICollection<Tender> Tenders { get; set; } = new List<Tender>();

        public virtual ICollection<FAQ> FAQs { get; set; } = new List<FAQ>();
        public virtual ICollection<Vacancy> Vacancies { get; set; } = new List<Vacancy>();
        public virtual ICollection<WelcomeContent> WelcomeContents { get; set; }=new List<WelcomeContent>();

        public virtual ICollection<BrowseCase> BrowseCases { get; set; } = new List<BrowseCase>();
    }
}