namespace CommunityCourtOfJustice.Domain.Entities {

    public partial class AdminUser {
        public int AdminUserId {
            get; set;
        }

        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;

        public string? OTP {
            get; set;
        }

        public DateTime? OTPGeneratedAt {
            get; set;
        }

        public bool? IsOTPVerified {
            get; set;
        }

        public bool? IsActive {
            get; set;
        }

        public DateTime CreatedAt {
            get; set;
        }

        public DateTime? UpdatedAt {
            get; set;
        }

        public bool IsDeleted {
            get; set;
        }

        //public virtual UserRole UserRoles { get; set; } = new UserRole();
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();


        public virtual ICollection<AboutUsContent> AboutUsContentCreatedByNavigations { get; set; } = new List<AboutUsContent>();

        public virtual ICollection<AboutUsContent> AboutUsContentUpdatedByNavigations { get; set; } = new List<AboutUsContent>();
        public virtual ICollection<AboutUsContent> AboutUsContentDeletedByNavigations { get; set; } = new List<AboutUsContent>();

        public virtual ICollection<AboutUsFile> AboutUsFiles { get; set; } = new List<AboutUsFile>();

        public virtual ICollection<AboutUsSection> AboutUsSectionCreatedByNavigations { get; set; } = new List<AboutUsSection>();

        public virtual ICollection<AboutUsSection> AboutUsSectionUpdatedByNavigations { get; set; } = new List<AboutUsSection>();

        public virtual ICollection<Banner> BannerCreatedByNavigations { get; set; } = new List<Banner>();

        public virtual ICollection<Banner> BannerUpdatedByNavigations { get; set; } = new List<Banner>();

        public virtual ICollection<Banner> BannerDeletedByNavigations { get; set; } = new List<Banner>();
        public virtual ICollection<Case> CaseCreatedByNavigations { get; set; } = new List<Case>();

        public virtual ICollection<Case> CaseUpdatedByNavigations { get; set; } = new List<Case>();

        public virtual ICollection<CauseOrganogram> CauseOrganogramCreatedByNavigations { get; set; } = new List<CauseOrganogram>();

        public virtual ICollection<CauseOrganogram> CauseOrganogramUpdatedByNavigations { get; set; } = new List<CauseOrganogram>();
        public virtual ICollection<CauseOrganogram> CauseOrganogramDeletedByNavigations { get; set; } = new List<CauseOrganogram>();
        public virtual ICollection<ContactInfo> ContactInfoCreatedByNavigations { get; set; } = new List<ContactInfo>();

        public virtual ICollection<ContactInfo> ContactInfoUpdatedByNavigations { get; set; } = new List<ContactInfo>();
        public virtual ICollection<ContactInfo> ContactInfoDeletedByNavigations { get; set; } = new List<ContactInfo>();
        public virtual ICollection<CourtInformation> CourtInformationCreatedByNavigations { get; set; } = new List<CourtInformation>();

        public virtual ICollection<CourtInformation> CourtInformationUpdatedByNavigations { get; set; } = new List<CourtInformation>();
        public virtual ICollection<CourtInformation> CourtInformationDeletedByNavigations { get; set; } = new List<CourtInformation>();
        public virtual ICollection<Document> DocumentCreatedByNavigations { get; set; } = new List<Document>();

        public virtual ICollection<Document> DocumentUpdatedByNavigations { get; set; } = new List<Document>();
        public virtual ICollection<Document> DocumentDeletedByNavigations { get; set; } = new List<Document>();
        public virtual ICollection<Event> EventCreatedByNavigations { get; set; } = new List<Event>();

        public virtual ICollection<Event> EventUpdatedByNavigations { get; set; } = new List<Event>();
        public virtual ICollection<Event> EventDeletedByNavigations { get; set; } = new List<Event>();
        public virtual ICollection<EmailTemplate> CreatedEmailTemplates { get; set; } = new List<EmailTemplate>();
        public virtual ICollection<EmailTemplate> UpdatedEmailTemplates { get; set; } = new List<EmailTemplate>();
        public virtual ICollection<EmailTemplate> DeletedEmailTemplates { get; set; } = new List<EmailTemplate>();


        public virtual ICollection<FAQ> FAQCreatedByNavigations { get; set; } = new List<FAQ>();

        public virtual ICollection<FAQ> FAQUpdatedByNavigations { get; set; } = new List<FAQ>();
        public virtual ICollection<FAQ> FAQDeletedByNavigations { get; set; } = new List<FAQ>();

        public virtual ICollection<Judge> JudgeCreatedByNavigations { get; set; } = new List<Judge>();

        public virtual ICollection<Judge> JudgeUpdatedByNavigations { get; set; } = new List<Judge>();
        public virtual ICollection<Judge> JudgeDeletedByNavigations { get; set; } = new List<Judge>();

        public virtual ICollection<Legal> LegalCreatedByNavigations { get; set; } = new List<Legal>();

        public virtual ICollection<Legal> LegalUpdatedByNavigations { get; set; } = new List<Legal>();
        public virtual ICollection<Legal> LegalDeletedByNavigations { get; set; } = new List<Legal>();
        public virtual ICollection<LegalResource> LegalResourceCreatedByNavigations { get; set; } = new List<LegalResource>();

        public virtual ICollection<LegalResource> LegalResourceUpdatedByNavigations { get; set; } = new List<LegalResource>();
        public virtual ICollection<LegalResource> LegalResourceDeletedByNavigations { get; set; } = new List<LegalResource>();

        public virtual ICollection<Medium> MediumCreatedByNavigations { get; set; } = new List<Medium>();

        public virtual ICollection<Medium> MediumUpdatedByNavigations { get; set; } = new List<Medium>();
        public virtual ICollection<Medium> MediumDeletedByNavigations { get; set; } = new List<Medium>();

        public virtual ICollection<Multimedium> MultimediaCreatedByNavigations { get; set; } = new List<Multimedium>();
        public virtual ICollection<Multimedium> MultimediaUpdatedByNavigations { get; set; } = new List<Multimedium>();
        public virtual ICollection<Multimedium> MultimediaDeletedByNavigations { get; set; } = new List<Multimedium>();
        public virtual ICollection<Menu> MenuCreatedByNavigations { get; set; } = new List<Menu>();

        public virtual ICollection<Menu> MenuUpdatedByNavigations { get; set; } = new List<Menu>();

        public virtual ICollection<Message> MessageCreatedByNavigations { get; set; } = new List<Message>();

        public virtual ICollection<Message> MessageUpdatedByNavigations { get; set; } = new List<Message>();

        public virtual ICollection<NewsAndUpdate> NewsAndUpdateCreatedByNavigations { get; set; } = new List<NewsAndUpdate>();

        public virtual ICollection<NewsAndUpdate> NewsAndUpdateUpdatedByNavigations { get; set; } = new List<NewsAndUpdate>();

        public virtual ICollection<NewsletterSubscription> NewsletterSubscriptionsDeletedByNavigation { get; set; } = new List<NewsletterSubscription>();


        public virtual ICollection<NoticeRegistration> NoticeRegistrationCreatedByNavigations { get; set; } = new List<NoticeRegistration>();

        public virtual ICollection<NoticeRegistration> NoticeRegistrationUpdatedByNavigations { get; set; } = new List<NoticeRegistration>();
        public virtual ICollection<NoticeRegistration> NoticeRegistrationDeletedByNavigations { get; set; } = new List<NoticeRegistration>();

        public virtual ICollection<Publication> PublicationCreatedByNavigations { get; set; } = new List<Publication>();

        public virtual ICollection<Publication> PublicationUpdatedByNavigations { get; set; } = new List<Publication>();
        public virtual ICollection<Publication> PublicationDeletedByNavigations { get; set; } = new List<Publication>();

        //permission
        public virtual ICollection<Permission> PermissionCreatedByNavigations { get; set; } = new List<Permission>();
        public virtual ICollection<Permission> PermissionUpdatedByNavigations { get; set; } = new List<Permission>();
        public virtual ICollection<Permission> PermissionDeletedByNavigations { get; set; } = new List<Permission>();


        //Rolepermission
        public virtual ICollection<RolePermission> RolePermissionCreatedByNavigations { get; set; } = new List<RolePermission>();
        public virtual ICollection<RolePermission> RolePermissionUpdatedByNavigations { get; set; } = new List<RolePermission>();
        public virtual ICollection<RolePermission> RolePermissionDeletedByNavigations { get; set; } = new List<RolePermission>();


        public virtual ICollection<QuickLink> QuickLinkCreatedByNavigations { get; set; } = new List<QuickLink>();

        public virtual ICollection<QuickLink> QuickLinkUpdatedByNavigations { get; set; } = new List<QuickLink>();
        public virtual ICollection<QuickLink> QuickLinkDeletedByNavigations { get; set; } = new List<QuickLink>();
        public virtual ICollection<Role> RoleCreatedByNavigations { get; set; } = new List<Role>();

        public virtual ICollection<Role> RoleUpdatedByNavigations { get; set; } = new List<Role>();
        public virtual ICollection<Role> RoleDeletedByNavigations { get; set; } = new List<Role>();
        public virtual ICollection<SocialMediaLink> SocialMediaLinkCreatedByNavigations { get; set; } = new List<SocialMediaLink>();

        public virtual ICollection<SocialMediaLink> SocialMediaLinkUpdatedByNavigations { get; set; } = new List<SocialMediaLink>();
        public virtual ICollection<SocialMediaLink> SocialMediaLinkDeletedByNavigations { get; set; } = new List<SocialMediaLink>();
        public virtual ICollection<StructureContent> StructureContentCreatedByNavigations { get; set; } = new List<StructureContent>();

        public virtual ICollection<StructureContent> StructureContentUpdatedByNavigations { get; set; } = new List<StructureContent>();
        public virtual ICollection<StructureContent> StructureContentDeletedByNavigations { get; set; } = new List<StructureContent>();
        public virtual ICollection<Tender> TenderCreatedByNavigations { get; set; } = new List<Tender>();

        public virtual ICollection<Tender> TenderUpdatedByNavigations { get; set; } = new List<Tender>();
        public virtual ICollection<Tender> TenderDeletedByNavigations { get; set; } = new List<Tender>();

        public virtual ICollection<UserRole> UserRoleCreatedByNavigations { get; set; } = new List<UserRole>();

        public virtual ICollection<UserRole> UserRoleUpdatedByNavigations { get; set; } = new List<UserRole>();
        public virtual ICollection<UserRole> UserRoleDeletedByNavigations { get; set; } = new List<UserRole>();


        public virtual ICollection<Vacancy> VacancyCreatedByNavigations { get; set; } = new List<Vacancy>();

        public virtual ICollection<Vacancy> VacancyUpdatedByNavigations { get; set; } = new List<Vacancy>();
        public virtual ICollection<Vacancy> VacancyDeletedByNavigations { get; set; } = new List<Vacancy>();

        public virtual ICollection<WelcomeContent> WelcomeContentCreatedByNavigation { get; set; } = new List<WelcomeContent>();
        public virtual ICollection<WelcomeContent> WelcomeContentUpdatedByNavigation { get; set; } = new List<WelcomeContent>();
        public virtual ICollection<WelcomeContent> WelcomeContentsDeletedByNavigation { get; set; } = new List<WelcomeContent>();

    }
}