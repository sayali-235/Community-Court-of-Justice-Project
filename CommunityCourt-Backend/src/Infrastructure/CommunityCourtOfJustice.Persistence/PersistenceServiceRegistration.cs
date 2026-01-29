using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Persistence.Contexts;
using CommunityCourtOfJustice.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityCourtOfJustice.Persistence {
    public static class PersistenceServiceRegistration {
        public static IServiceCollection AddInterfaceServices(this IServiceCollection services, IConfiguration configuration) {
            services.AddDbContext<ApplicationDbContext>(options => {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            services.AddScoped<IAdminUserRepository, AdminUserRepository>();
            services.AddScoped<IHomePageRepository, HomePageRepository>();
            services.AddScoped<INewsLetterSubscriptonRepository, NewsLetterSubscriptonRepository>();
            services.AddScoped<IAboutUsRepository, AboutUsRepository>();
            services.AddScoped<IHeaderRepository, HeaderRepository>();
            services.AddScoped<ILanguageRepository, LanguageRepository>();
            services.AddScoped<IMessageCenterRepository, MessageCenterRepository>();
            services.AddScoped<IMenuRepository, MenuRepository>();
            services.AddScoped<IFooterRepository, FooterRepository>();
            services.AddScoped<INewsAndUpdatesRepository, NewsAndUpdatesRepository>();
            services.AddScoped<ICaseRepository,CasesRepository>();
            services.AddScoped<INewsLetterLoggingRepository,NewsLetterLoggingRepository>();
            services.AddScoped<IMultimediaRepository, MultimediaRepository>();
            services.AddScoped<IEmailTemplateRepository,EmailTemplateRepository>();
            services.AddScoped<IBrowseCaseRepository,BrowseCaseRepository>();
            services.AddScoped<IStructureContentRepository, StructureContentRepository>();
            services.AddScoped<ICauseOrganogramRepository, CauseOrganogramRepository>();
            services.AddScoped<IJudgeRepository, JudgeRepository>();          
            services.AddScoped<INoticeOfRegistration,NoticeOfRegistrationRepository>();
            services.AddScoped<ILegalResourcesRepository, LegalResourceRepository>();
            services.AddScoped<IDownloadMediaLogRepository, DownloadMediaLogRepository>();
            services.AddScoped<IEventRepository, EventRepository>();
            services.AddScoped<IRoleRepository , RoleRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();



            services.AddScoped<IUserRoleRepository,UserRoleRepository>();
            return services;

        }
    }
}
