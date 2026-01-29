using CommunityCourtOfJustice.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Contexts {

    public partial class ApplicationDbContext : DbContext {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) {
        }

        public virtual DbSet<AboutUsContent> AboutUsContents {
            get; set;
        }

        public virtual DbSet<AboutUsFile> AboutUsFiles {
            get; set;
        }

        public virtual DbSet<AboutUsSection> AboutUsSections {
            get; set;
        }

        public virtual DbSet<AdminUser> AdminUsers {
            get; set;
        }

        public virtual DbSet<Banner> Banners {
            get; set;
        }

        public virtual DbSet<Case> Cases {
            get; set;
        }

        public virtual DbSet<CauseOrganogram> CauseOrganograms {
            get; set;
        }

        public virtual DbSet<ContactInfo> ContactInfos {
            get; set;
        }

        public virtual DbSet<CourtInformation> CourtInformations {
            get; set;
        }

        public virtual DbSet<Document> Documents {
            get; set;
        }
        public virtual DbSet<DownloadMediaLog> DownloadMediaLogs {
            get; set;
        }

        public virtual DbSet<Event> Events {
            get; set;
        }
        public virtual DbSet<EmailTemplate> EmailTemplates {
            get; set;
        }

        public virtual DbSet<FAQ> FAQs {
            get; set;
        }

        public virtual DbSet<Judge> Judges {
            get; set;
        }

        public virtual DbSet<Language> Languages {
            get; set;
        }

        public virtual DbSet<Legal> Legals {
            get; set;
        }

        public virtual DbSet<LegalResource> LegalResources {
            get; set;
        }

        public virtual DbSet<Medium> Media {
            get; set;
        }
        public virtual DbSet<Multimedium> Multimedia {
            get; set;
        }
        public virtual DbSet<Menu> Menus {
            get; set;
        }

        public virtual DbSet<Message> Messages {
            get; set;
        }

        public virtual DbSet<NewsAndUpdate> NewsAndUpdates {
            get; set;
        }

        public virtual DbSet<NewsletterSubscriptionLog> NewsletterSubscriptionLogs {
            get; set;
        }

        public virtual DbSet<NewsletterSubscription> NewsletterSubscriptions {
            get; set;
        }

        public virtual DbSet<NoticeRegistration> NoticeRegistrations {
            get; set;
        }

        public virtual DbSet<Publication> Publications {
            get; set;
        }

        public virtual DbSet<Permission> Permissions
        {
            get; set;
        }

        public virtual DbSet<QuickLink> QuickLinks {
            get; set;
        }

        public virtual DbSet<Role> Roles {
            get; set;
        }

        public virtual DbSet<RolePermission> RolePermissions
        {
            get; set;
        }

        public virtual DbSet<SocialMediaLink> SocialMediaLinks {
            get; set;
        }

        public virtual DbSet<StructureContent> StructureContents {
            get; set;
        }

        public virtual DbSet<Tender> Tenders {
            get; set;
        }

        public virtual DbSet<UserRole> UserRoles {
            get; set;
        }

        public virtual DbSet<Vacancy> Vacancies {
            get; set;
        }

        public virtual DbSet<WelcomeContent> WelcomeContents {
            get; set;
        }

        public virtual DbSet<BrowseCase> BrowseCases {
            get; set;
        }



        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            modelBuilder.HasDefaultSchema("Community_dbuser");

            modelBuilder.Entity<AboutUsContent>(entity => {
                entity.HasKey(e => e.AboutUsContentId).HasName("PK__AboutUsC__3269D6857BF5CA76");

                entity.ToTable("AboutUsContent", "dbo");

                entity.Property(e => e.Content).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.ImagePath)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.HasOne(d => d.AboutUsSection).WithMany(p => p.AboutUsContents)
                    .HasForeignKey(d => d.AboutUsSectionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_AboutUsContent_Section");

                entity.HasOne(d => d.Menu).WithMany()
                   .HasForeignKey(d => d.MenuId)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("FK_AboutUsContent_MenuId");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AboutUsContentCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_AboutUsContent_CreatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.AboutUsContentDeletedByNavigations)
                    .HasForeignKey(d => d.DeletedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_AboutUsContent_DeletedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.AboutUsContents)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_AboutUsContent_Language");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.AboutUsContentUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_AboutUsContent_UpdatedBy");
            });

            modelBuilder.Entity<AboutUsFile>(entity => {
                entity.HasKey(e => e.AboutUsFileId).HasName("PK__AboutUsF__652F4A3828E0ED45");

                entity.ToTable("AboutUsFile", "dbo");

                entity.Property(e => e.FileName)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.FilePath)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.UploadedAt).HasColumnType("datetime");

                entity.HasOne(d => d.AboutUsContent).WithMany(p => p.AboutUsFiles)
                    .HasForeignKey(d => d.AboutUsContentId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_AboutUsFile_Content");

                entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.AboutUsFiles)
                    .HasForeignKey(d => d.UploadedBy)
                    .HasConstraintName("FK_AboutUsFile_UploadedBy");
            });

            modelBuilder.Entity<AboutUsSection>(entity => {
                entity.HasKey(e => e.AboutUsSectionId).HasName("PK__AboutUsS__917E8472196A6932");

                entity.ToTable("AboutUsSection", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.SectionName)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AboutUsSectionCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_AboutUsSection_CreatedBy");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.AboutUsSectionUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_AboutUsSection_UpdatedBy");
            });

            modelBuilder.Entity<AdminUser>(entity => {
                entity.HasKey(e => e.AdminUserId).HasName("PK__AdminUse__02DDFE7BB388457C");

                entity.ToTable("AdminUser", "dbo");

                entity.HasIndex(e => e.Email, "UQ__AdminUse__A9D1053498FDCAA9").IsUnique();

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.Email)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.IsOTPVerified).HasDefaultValue(false);
                entity.Property(e => e.OTP)
                    .HasMaxLength(10)
                    .IsUnicode(false);
                entity.Property(e => e.OTPGeneratedAt).HasColumnType("datetime");
                entity.Property(e => e.Password)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.UserName)
                    .HasMaxLength(255)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Banner>(entity => {
                entity.HasKey(e => e.BannerId).HasName("PK__Banners__32E86AD13660C923");

                entity.ToTable("Banners", "dbo");

                entity.Property(e => e.BannerText).HasMaxLength(255);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.ImagePath).HasMaxLength(255);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.DeletedAt).HasColumnType("datetime");


                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.BannerCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Banners_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.Banners)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Banners_Languages");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.BannerUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Banners_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.BannerDeletedByNavigations)
                   .HasForeignKey(d => d.DeletedBy)
                   .HasConstraintName("FK_Banners_DeletedBy");

            });

            modelBuilder.Entity<Case>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__Cases__3214EC0735A25690");

                entity.ToTable("Cases", "dbo");

                entity.HasIndex(e => e.CaseNumber, "UQ__Cases__103BB8D8D4412E48").IsUnique();

                entity.Property(e => e.CaseNumber).HasMaxLength(255);
                entity.Property(e => e.Country).HasMaxLength(50);
                entity.Property(e => e.DocumentPath).HasMaxLength(255);
                entity.Property(e => e.JudgeRapporteur).HasMaxLength(100);
                //entity.Property(e => e.Language).HasMaxLength(50);
                entity.Property(e => e.LegalIssues).HasMaxLength(255);
                entity.Property(e => e.NatureOfCase).HasMaxLength(100);
                entity.Property(e => e.PartiesInvolved).HasMaxLength(255);
                entity.Property(e => e.DecisionNumber).HasMaxLength(200);
                entity.Property(e => e.TypeofDecision).HasMaxLength(200);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.SuitNumber)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.Title).HasMaxLength(200);

                entity.Property(e => e.Content).HasColumnType("nvarchar(max)");
                entity.Property(e => e.PartyName).HasMaxLength(50);


                entity.HasOne(d => d.DeletedByNavigation)
                    .WithMany()
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK_Cases_DeletedBy");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CaseCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Cases_CreatedBy");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.CaseUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Cases_UpdatedBy");

                entity.HasOne(d => d.Language).WithMany()
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.Restrict) // or CASCADE, depending on your logic
                    .HasConstraintName("FK_Cases_Language");
            });

            modelBuilder.Entity<CauseOrganogram>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__CauseOrg__3214EC07623077EF");

                entity.ToTable("CauseOrganogram", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.FilePath).HasMaxLength(255);
                entity.Property(e => e.Title).HasMaxLength(200);
                entity.Property(e => e.TypeOfPage)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.DeletedAt).HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CauseOrganogramCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CauseOrganogram_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.CauseOrganograms)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CauseOrganogram_Language");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.CauseOrganogramUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_CauseOrganogram_UpdatedBy");
                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.CauseOrganogramDeletedByNavigations)
                   .HasForeignKey(d => d.DeletedBy)
                   .HasConstraintName("FK_CauseOrganogram_DeletedBy");
            });

            modelBuilder.Entity<ContactInfo>(entity => {
                entity.HasKey(e => e.ContactInfoId).HasName("PK__ContactI__7B7333F953B17219");

                entity.ToTable("ContactInfo", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.Email)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.DeletedAt).HasColumnType("datetime");
                entity.Property(e => e.WebsiteLink)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ContactInfoCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ContactInfo_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.ContactInfos)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ContactInfo_Languages");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.ContactInfoUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_ContactInfo_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.ContactInfoDeletedByNavigations)
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK_ContactInfo_DeletedBy");
            });

            modelBuilder.Entity<CourtInformation>(entity => {
                entity.HasKey(e => e.CourtInfoId).HasName("PK__CourtInf__56BE9DE023DE64F9");

                entity.ToTable("CourtInformation", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.LogoPath).HasMaxLength(255);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.DeletedAt).HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CourtInformationCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CourtInfo_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.CourtInformations)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CourtInfo_Language");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.CourtInformationUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_CourtInfo_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.CourtInformationDeletedByNavigations)
                   .HasForeignKey(d => d.DeletedBy)
                   .HasConstraintName("FK_CourtInformation_DeletedBy");
            });

            modelBuilder.Entity<Document>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__Document__3214EC07BF00EB6B");

                entity.ToTable("Documents", "dbo");

                entity.Property(e => e.FilePath).HasMaxLength(255);
                entity.Property(e => e.Language).HasMaxLength(50);
                entity.Property(e => e.Title).HasMaxLength(200);

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DocumentCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Documents_CreatedBy");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.DocumentUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Documents_UploadedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.DocumentDeletedByNavigations)
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK_Documents_DeletedBy");
            });

            modelBuilder.Entity<DownloadMediaLog>(entity => {
                entity.HasKey(e => e.UserId).HasName("PK__Download__1788CC4C72437FB4");
                entity.ToTable("DownloadMediaLogs", "dbo");

                entity.Property(e => e.UserId)
                      .ValueGeneratedOnAdd(); // This makes it Identity in SQL Server

                entity.Property(e => e.Email)
                      .IsRequired()
                      .HasMaxLength(255);

                entity.Property(e => e.FilePath)
                      .IsRequired();

                entity.Property(e => e.DownloadedAt)
                      .HasDefaultValueSql("GETDATE()"); // Default current timestamp
            });

            modelBuilder.Entity<Event>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__Events__3214EC07837BEC9E");
                entity.Property(e => e.Title).HasMaxLength(200);
                entity.ToTable("Events", "dbo");

                entity.Property(e => e.Event_Type)
                     .HasMaxLength(50)
                     .IsUnicode(false);
                entity.Property(e => e.FileUrl)
                    .HasColumnType("nvarchar(200)")
                    .IsRequired(false);


                entity.HasOne(d => d.Case).WithMany(p => p.Events)
                    .HasForeignKey(d => d.Case_Id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Events_Case_Id");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EventCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Events_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.Events)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Events_LanguageId");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.EventUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Events_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.EventDeletedByNavigations)
                 .HasForeignKey(d => d.DeletedBy)
                 .HasConstraintName("FK_Events_DeletedBy");
            });
            modelBuilder.Entity<EmailTemplate>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__EmailTem__3214EC07FAF25098");

                entity.ToTable("EmailTemplates", "dbo");

                entity.Property(e => e.Name)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Subject)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Body)
                    .HasColumnType("text");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime");

                entity.Property(e => e.UpdatedAt)
                    .HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.CreatedEmailTemplates)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EmailTemplates_CreatedBy");

                entity.HasOne(d => d.DeletedByNavigation)
                    .WithMany(p => p.DeletedEmailTemplates)
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK_EmailTemplates_DeletedBy");


                entity.HasOne(d => d.UpdatedByNavigation)
                    .WithMany(p => p.UpdatedEmailTemplates)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_EmailTemplates_UpdatedBy");
            });


            modelBuilder.Entity<FAQ>(entity => {
                entity.HasKey(e => e.FAQId).HasName("PK__FAQs__4B89D182A91EA6D4");

                entity.ToTable("FAQs", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.Question)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.FAQCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FAQs_CreatedBy");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.FAQUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_FAQs_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.FAQDeletedByNavigations)
                    .HasForeignKey(d => d.DeletedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FAQs_DeletedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.FAQs)
                   .HasForeignKey(d => d.LanguageId)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("FK_FAQs_Language");

            });

            modelBuilder.Entity<Judge>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__Judge__3214EC07801DCD5C");

                entity.ToTable("Judge", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.Designation)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.ImageUrl)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.JudgeType)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.Name)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.DeletedAt).HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.JudgeCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Judge_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.Judges)
                    .HasForeignKey(d => d.LanguageId)
                    .HasConstraintName("FK_Judge_Language");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.JudgeUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Judge_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.JudgeDeletedByNavigations)
                   .HasForeignKey(d => d.DeletedBy)
                   .HasConstraintName("FK_Judge_DeletedBy");
            });

            modelBuilder.Entity<Language>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__Language__3214EC0769D2166C");

                entity.ToTable("Languages", "dbo");

                entity.HasIndex(e => e.Code, "UQ__Language__A25C5AA727B97124").IsUnique();

                entity.Property(e => e.Code)
                    .HasMaxLength(5)
                    .IsUnicode(false);
                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Legal>(entity => {
                entity.HasKey(e => e.LegalId).HasName("PK__Legal__C23AAA4F5325ADB4");

                entity.ToTable("Legal", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.Url)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.LegalCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Legal_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.Legals)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Legal_Languages");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.LegalUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Legal_UpdatedBy");
                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.LegalDeletedByNavigations)
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK_Legal_DeletedBy");
            });

            modelBuilder.Entity<LegalResource>(entity => {
                entity.HasKey(e => e.LegalResourceId).HasName("PK__LegalRes__019F14D2E0E3223A");

                entity.ToTable("LegalResources", "dbo");

                entity.Property(e => e.Title)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.Content)
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.FileUrl)
                    .HasMaxLength(200)
                    .IsUnicode(true);

                entity.Property(e => e.PageType)
                  .HasMaxLength(50)
                  .IsUnicode(false);

                entity.HasOne(d => d.Menu).WithMany()
                 .HasForeignKey(d => d.MenuId)
                 .OnDelete(DeleteBehavior.ClientSetNull)
                 .HasConstraintName("FK_LegalResources_Menus_MenuId");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.UpdatedAt)
                    .HasColumnType("datetime");

                entity.Property(e => e.DeletedAt)
                    .HasColumnType("datetime");

                entity.Property(e => e.IsDeleted)
                    .HasDefaultValue(false);

                // FK: CreatedBy
                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.LegalResourceCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_LegalResource_CreatedBy");

                // FK: UpdatedBy
                entity.HasOne(d => d.UpdatedByNavigation)
                    .WithMany(p => p.LegalResourceUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_LegalResource_UpdatedBy");

                // FK: DeletedBy
                entity.HasOne(d => d.DeletedByNavigation)
                    .WithMany(p => p.LegalResourceDeletedByNavigations)
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK_LegalResource_DeletedBy");

                // FK: Language
                entity.HasOne(d => d.Language)
                    .WithMany(p => p.LegalResources)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_LegalResource_Language");
            });

            modelBuilder.Entity<Medium>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__Media__3214EC07301B649C");

                entity.ToTable("Media", "dbo");

                entity.Property(e => e.File_Type)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.Refrence_Type)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MediumCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Media_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.Media)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Media_LanguageId");

                entity.HasOne(d => d.Refrence).WithMany(p => p.Media)
                    .HasForeignKey(d => d.Refrence_Id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Media_Refrence_Id");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.MediumUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Media_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.MediumDeletedByNavigations)
                   .HasForeignKey(d => d.DeletedBy)
                   .HasConstraintName("FK_Multimedia_DeletedBy");
            });
            modelBuilder.Entity<Multimedium>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__Multimed__3214EC076756686A");

                entity.ToTable("Multimedia", "dbo");

                entity.Property(e => e.Title)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Description)
                    .IsUnicode(true);

                entity.Property(e => e.FilePath)
                    .HasColumnName("File_Path")
                    .HasMaxLength(200)
                    .IsUnicode(false);


                entity.Property(e => e.FileUrl)
                    .IsUnicode(true);

                entity.Property(e => e.FileType)
                    .HasColumnName("File_Type")
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.IsDeleted)
                    .HasDefaultValue(false);

                // Foreign Keys
                entity.HasOne(d => d.Language)
                    .WithMany(p => p.Multimedia)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Multimedia_Language");

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.MultimediaCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Multimedia_CreatedBy");

                entity.HasOne(d => d.UpdatedByNavigation)
                    .WithMany(p => p.MultimediaUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Multimedia_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation)
                    .WithMany(p => p.MultimediaDeletedByNavigations)
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK_Multimedia_DeletedBy");
            });


            modelBuilder.Entity<Menu>(entity => {
                entity.HasKey(e => e.MenuId).HasName("PK__Menus__C99ED23093D702E9");

                entity.ToTable("Menus", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.PageUrl).HasMaxLength(255);
                entity.Property(e => e.Title).HasMaxLength(100);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                //entity.HasMany(e => e.AboutUsContents)
                //.WithOne(e => e.Menu)
                //.HasForeignKey(e => e.MenuId)
                //.OnDelete(DeleteBehavior.ClientSetNull)
                //.HasConstraintName("FK_AboutUsContent_Menu");


                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MenuCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Menus_CreatedBy");

                entity.HasOne(d => d.ParentMenu).WithMany(p => p.InverseParentMenu)
                    .HasForeignKey(d => d.ParentMenuId)
                    .HasConstraintName("FK_Menus_Parent");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.MenuUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Menus_UpdatedBy");

                entity.HasOne(d => d.Language)
                    .WithMany(p => p.Menus)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Menus_Languages");
            });

            modelBuilder.Entity<Message>(entity => {
                entity.HasKey(e => e.MessageId).HasName("PK__Messages__C87C0C9CFC41A150");

                entity.ToTable("Messages", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.Email).HasMaxLength(150);
                entity.Property(e => e.MessageContent).HasMaxLength(500);
                entity.Property(e => e.Name).HasMaxLength(150);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MessageCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Messages_CreatedBy");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.MessageUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Messages_UpdatedBy");
            });

            modelBuilder.Entity<NewsAndUpdate>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__NewsAndU__3214EC07B4325FE8");

                entity.ToTable("NewsAndUpdates", "dbo");

                entity.Property(e => e.Type)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.FileType)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.FilePath)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.MaintenanceAlertStartDate)
                    .HasColumnType("datetime");

                entity.Property(e => e.MaintenanceAlertEndDate)
                    .HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.NewsAndUpdateCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_NewsAndUpdates_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.NewsAndUpdates)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_NewsAndUpdates_LanguageId");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.NewsAndUpdateUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_NewsAndUpdates_UpdatedBy");


                entity.HasOne(d => d.DeletedByNavigation)
                    .WithMany()
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK_NewsAndUpdates_DeletedBy");

            });

            modelBuilder.Entity<NewsletterSubscription>(entity => {
                entity.HasKey(e => e.SubscriptionId).HasName("PK__Newslett__9A2B249D43B8B35D");

                entity.ToTable("NewsletterSubscriptions", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.Email).HasMaxLength(150);
                entity.Property(e => e.Name).HasMaxLength(150);

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.NewsletterSubscriptionsDeletedByNavigation)
                    .HasForeignKey(d => d.DeletedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_NewsLetterSubscriptions_DeletedBy");


            });

            modelBuilder.Entity<NoticeRegistration>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__NoticeRe__3214EC07A1EDA083");

                entity.ToTable("NoticeRegistration", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.FilePath)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.NoticeRegistrationCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Notice_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.NoticeRegistrations)
                    .HasForeignKey(d => d.LanguageId)
                    .HasConstraintName("FK_Notice_Language");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.NoticeRegistrationDeletedByNavigations)
                    .HasForeignKey(d => d.DeletedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_NoticeRegistration_DeletedBy");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.NoticeRegistrationUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Notice_UpdatedBy");
            });

            modelBuilder.Entity<Publication>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__Publicat__3214EC07B144F000");

                entity.ToTable("Publications", "dbo");

                entity.Property(e => e.FilePath).HasMaxLength(255);
                entity.Property(e => e.Title).HasMaxLength(200);
                entity.Property(e => e.Type).HasMaxLength(50);

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PublicationCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Publications_CreatedBy");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.PublicationUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Publications_UpdatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.Publications)
                    .HasForeignKey(d => d.LanguageId)
                    .HasConstraintName("FK_Publications_Language");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.PublicationDeletedByNavigations)
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK_Publications_DeletedBy");
            });

            modelBuilder.Entity<QuickLink>(entity => {
                entity.HasKey(e => e.QuickLinkId).HasName("PK__QuickLin__147439CB8F84CB9A");

                entity.ToTable("QuickLink", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.Url)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.QuickLinkCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_QuickLink_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.QuickLinks)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_QuickLink_Languages");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.QuickLinkUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_QuickLink_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.QuickLinkDeletedByNavigations)
                   .HasForeignKey(d => d.DeletedBy)
                   .HasConstraintName("FK_QuickLink_DeletedBy");
            });

            modelBuilder.Entity<Role>(entity => {
                entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1A2A8F6AEA");

                entity.ToTable("Roles", "dbo");

                entity.Property(e => e.RoleName)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<SocialMediaLink>(entity => {
                entity.HasKey(e => e.SocialMediaLinkId).HasName("PK__SocialMe__190AF770E4E4D017");

                entity.ToTable("SocialMediaLink", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.IconPath)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.PlatformName)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.PlatformUrl)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.DeletedAt).HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SocialMediaLinkCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_SocialMediaLink_CreatedBy");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.SocialMediaLinkUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_SocialMediaLink_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.SocialMediaLinkDeletedByNavigations)
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK_SocialMediaLink_DeletedBy");
            });

            modelBuilder.Entity<StructureContent>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__Structur__3214EC07EDB4A93A");

                entity.ToTable("StructureContent", "dbo");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.ImagePath)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.DeletedAt).HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.StructureContentCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StructureContent_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.StructureContents)
                    .HasForeignKey(d => d.LanguageId)
                    .HasConstraintName("FK_StructureContent_Language");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.StructureContentUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_StructureContent_UpdatedBy");
                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.StructureContentDeletedByNavigations)
                  .HasForeignKey(d => d.DeletedBy)
                  .HasConstraintName("FK_StructureContent_DeletedBy");
            });

            modelBuilder.Entity<Tender>(entity => {
                entity.HasKey(e => e.TenderId).HasName("PK__Tender__B21B42682E20D097");

                entity.ToTable("Tender", "dbo");

                entity.Property(e => e.Content).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.Details).HasColumnType("text");
                entity.Property(e => e.ImageUrl)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.PdfLink)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.DeletedAt).HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TenderCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Tender_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.Tenders)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Tender_Languages");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.TenderUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Tender_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.TenderDeletedByNavigations)
                   .HasForeignKey(d => d.DeletedBy)
                   .HasConstraintName("FK_Tender_DeletedBy");
            });

            //modelBuilder.Entity<UserRole>(entity =>
            //{
            //    entity
            //        .HasNoKey()
            //        .ToTable("UserRoles", "dbo");

            //    entity.HasOne(d => d.Role).WithMany()
            //        .HasForeignKey(d => d.RoleId)
            //        .OnDelete(DeleteBehavior.ClientSetNull)
            //        .HasConstraintName("FK_UserRoles_Roles");

            //    entity.HasOne(d => d.User).WithMany()
            //        .HasForeignKey(d => d.AdminUserId)
            //        .OnDelete(DeleteBehavior.ClientSetNull)
            //        .HasConstraintName("FK_UserRoles_AdminUser");
            //});

            modelBuilder.Entity<NewsletterSubscriptionLog>(entity => {
                entity.HasKey(e => e.Id).HasName("PK_NewsletterSubscriptionLogs");

                entity.ToTable("NewsletterSubscriptionLogs", "dbo");

                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.EndUserName) // <-- map new property
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");

                entity.Property(e => e.NewsAndUpdateId).IsRequired();

                // Optional: link to NewsAndUpdates table
                //entity.HasOne(e => e.NewsAndUpdate)
                //    .WithOne(n => n.NewsletterSubscriptionLog)
                //    .HasForeignKey<NewsletterSubscriptionLog>(e => e.NewsAndUpdateId)
                //    .OnDelete(DeleteBehavior.Cascade)
                //    .HasConstraintName("FK_NewsletterSubscriptionLogs_NewsAndUpdates");
            });


            modelBuilder.Entity<Vacancy>(entity => {
                entity.HasKey(e => e.VacancyId).HasName("PK__Vacancy__6456763F2BF5229A");

                entity.ToTable("Vacancy", "dbo");

                entity.Property(e => e.Content).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.Details).HasColumnType("text");
                entity.Property(e => e.ImageUrl)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .IsUnicode(false);
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.DeletedAt).HasColumnType("datetime");
                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.VacancyCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Vacancy_CreatedBy");

                entity.HasOne(d => d.Language).WithMany(p => p.Vacancies)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Vacancy_Languages");

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.VacancyUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Vacancy_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.VacancyDeletedByNavigations)
                   .HasForeignKey(d => d.DeletedBy)
                   .HasConstraintName("FK_Vacancy_DeletedBy");
            });

            // Role
            modelBuilder.Entity<Role>(entity => {
                entity.ToTable("Roles", "dbo");

                entity.HasKey(e => e.RoleId);

                entity.Property(e => e.RoleName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasIndex(e => e.RoleName)
                      .IsUnique();
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.DeletedAt).HasColumnType("datetime");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.RoleCreatedByNavigations)
                   .HasForeignKey(d => d.CreatedBy)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("FK_Roles_CreatedBy"); 

                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.RoleUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Roles_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.RoleDeletedByNavigations)
                   .HasForeignKey(d => d.DeletedBy)
                   .HasConstraintName("FK_Roles_DeletedBy");

            });

            // Permission
            modelBuilder.Entity<Permission>(entity => {
                entity.ToTable("Permissions", "dbo");

                entity.HasKey(e => e.PermissionId);

                entity.Property(e => e.ModuleName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasOne(d => d.Role)
                      .WithMany(p => p.permissions) // Correct navigation property
                      .HasForeignKey(d => d.RoleId)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("FK_Permissions_RoleId");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PermissionCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Permissions_CreatedBy");


                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.PermissionUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_Permissions_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.PermissionDeletedByNavigations)
                   .HasForeignKey(d => d.DeletedBy)
                   .HasConstraintName("FK_Permissions_DeletedBy");
            });

            // RolePermission (many-to-many: Role <-> Permission)
            modelBuilder.Entity<RolePermission>(entity => {
                entity.ToTable("RolePermissions", "dbo");

                entity.HasKey(e => e.RolePermissionId);

                entity.HasIndex(e => new { e.RoleId, e.PermissionId }).IsUnique();

                entity.HasOne(e => e.Role)
                      .WithMany(r => r.RolePermissions)
                      .HasForeignKey(e => e.RoleId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Permission)
                      .WithMany(p => p.RolePermissions)
                      .HasForeignKey(e => e.PermissionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.RolePermissionCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RolePermissions_CreatedBy");


                entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.RolePermissionUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_RolePermissions_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.RolePermissionDeletedByNavigations)
                   .HasForeignKey(d => d.DeletedBy)
                   .HasConstraintName("FK_RolePermissions_DeletedBy");
            });

            // AdminUser
            //modelBuilder.Entity<AdminUser>(entity =>
            //{
            //    entity.ToTable("AdminUsers", "dbo");

            //    entity.HasKey(e => e.AdminUserId);

            //    entity.Property(e => e.UserName)
            //          .IsRequired()
            //          .HasMaxLength(100);

            //    entity.Property(e => e.Email)
            //          .IsRequired()
            //          .HasMaxLength(200);

            //    entity.Property(e => e.Password)
            //          .IsRequired()
            //          .HasMaxLength(256);

            //    entity.Property(e => e.CreatedAt)
            //          .HasDefaultValueSql("GETDATE()");

            //    entity.Property(e => e.IsDeleted)
            //          .HasDefaultValue(false);
            //});

            // UserRole (many-to-many: AdminUser <-> Role)
            modelBuilder.Entity<UserRole>(entity => {
                entity.ToTable("UserRoles", "dbo");

                entity.HasKey(e => e.UserRoleId);

                entity.HasIndex(e => new { e.AdminUserId, e.RoleId }).IsUnique();

                entity.HasOne(e => e.User)
          .WithMany(u => u.UserRoles) // ✅ Use WithMany instead of WithOne
          .HasForeignKey(e => e.AdminUserId)
          .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Role)
                      .WithMany(r => r.UserRoles) // ✅ Add navigation property in Role
                      .HasForeignKey(e => e.RoleId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.UserRoleCreatedByNavigations)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_UserRoles_CreatedBy");

                entity.HasOne(d => d.UpdatedByNavigation)
                    .WithMany(p => p.UserRoleUpdatedByNavigations)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_UserRoles_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation)
                    .WithMany(p => p.UserRoleDeletedByNavigations)
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK_UserRoles_DeletedBy");
            });

            // Optional: Seed some basic roles and permissions here if needed




            modelBuilder.Entity<WelcomeContent>(entity => {
                entity.HasKey(e => e.Id).HasName("PK__WelcomeContent");

                entity.ToTable("WelcomeContent", "dbo");

                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Content)
                    .HasColumnType("text");

                entity.Property(e => e.ImagePath)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime");

                entity.Property(e => e.UpdatedAt)
                    .HasColumnType("datetime");
                entity.Property(e => e.DeletedAt)
                  .HasColumnType("datetime");

                entity.HasOne(d => d.Language)
                    .WithMany(p => p.WelcomeContents)
                    .HasForeignKey(d => d.LanguageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_WelcomeContents_Language");

                entity.HasOne(d => d.CreatedByNavigation)
                    .WithMany(p => p.WelcomeContentCreatedByNavigation)
                    .HasForeignKey(d => d.CreatedBy)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_WelcomeContents_CreatedBy");

                entity.HasOne(d => d.UpdatedByNavigation)
                    .WithMany(p => p.WelcomeContentUpdatedByNavigation)
                    .HasForeignKey(d => d.UpdatedBy)
                    .HasConstraintName("FK_WelcomeContents_UpdatedBy");

                entity.HasOne(d => d.DeletedByNavigation)
                    .WithMany(p => p.WelcomeContentsDeletedByNavigation)
                    .HasForeignKey(d => d.DeletedBy)
                    .HasConstraintName("FK_WelcomeContents_DeletedBy");
            });
            modelBuilder.Entity<BrowseCase>(entity => {


                entity.ToTable("BrowseCases", "dbo");
                entity.HasOne(b => b.Language)
                    .WithMany(l => l.BrowseCases)
                    .HasForeignKey(b => b.LanguageId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(b => b.NatureOfCase)
                    .HasMaxLength(100)
                    .IsRequired(false);

                // AdminUser FKs for CreatedBy, UpdatedBy, DeletedBy
                entity.HasOne(b => b.CreatedByNavigation)
                    .WithMany()
                    .HasForeignKey(b => b.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.UpdatedByNavigation)
                    .WithMany()
                    .HasForeignKey(b => b.UpdatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.DeletedByNavigation)
                    .WithMany()
                    .HasForeignKey(b => b.DeletedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                // Optional: You can configure datetime and bool properties if you need additional control
                entity.Property(b => b.CreatedAt)
                    .HasColumnType("datetime")
                    .IsRequired(false);

                entity.Property(b => b.UpdatedAt)
                    .HasColumnType("datetime")
                    .IsRequired(false);

                entity.Property(b => b.DeletedAt)
                    .HasColumnType("datetime")
                    .IsRequired(false);

                entity.Property(b => b.IsDeleted)
                    .HasDefaultValue(false)
                    .IsRequired();
            });


            OnModelCreatingPartial(modelBuilder);
        }







        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}