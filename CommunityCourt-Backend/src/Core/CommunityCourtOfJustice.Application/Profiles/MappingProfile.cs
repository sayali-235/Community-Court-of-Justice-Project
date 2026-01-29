using AutoMapper;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.AdminUserDto;
using CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto;
using CommunityCourtOfJustice.Application.Dtos.Case;
using CommunityCourtOfJustice.Application.Dtos.CauseOrganogramDto;
using CommunityCourtOfJustice.Application.Dtos.EventsDto;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using CommunityCourtOfJustice.Application.Dtos.JudgeDto;
using CommunityCourtOfJustice.Application.Dtos.LanguagesDto;
using CommunityCourtOfJustice.Application.Dtos.LegalResourceDto;
using CommunityCourtOfJustice.Application.Dtos.MenuDto;
using CommunityCourtOfJustice.Application.Dtos.MessageCenterDto;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Application.Dtos.Notice_Of_Registration;
using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using CommunityCourtOfJustice.Application.Dtos.PublicationDto;
using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using CommunityCourtOfJustice.Application.Dtos.RolePermissionDto;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using CommunityCourtOfJustice.Application.Dtos.UserRoleDto;
using CommunityCourtOfJustice.Domain.Entities;


namespace CommunityCourtOfJustice.Application.Profiles {
    public class MappingProfile : Profile {
        public MappingProfile() {
            //Home
            CreateMap<Banner, GetBannerDto>().ReverseMap();
            CreateMap<Banner, AddBannerDto>().ReverseMap();
            CreateMap<Banner, UpdateBannerDto>().ReverseMap();
            CreateMap<WelcomeContent, GetWelcomeContentDto>().ReverseMap();

            //About Us 
            CreateMap<AboutUsContent, AboutUsDto>();
            CreateMap<AboutUsSection, GetAllAboutUsSectionDto>();

            CreateMap<AboutUsContent, AddAboutUsContentDto>().ReverseMap();
            CreateMap<AboutUsContent, UpdateAboutUsContentDto>().ReverseMap();
            CreateMap<Menu, MenuDto>().ReverseMap();
            CreateMap<Menu, UpdateMenuDto>().ReverseMap();
            CreateMap<Menu, AddMenuDto>().ReverseMap();
            //.ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.InverseParentMenu.Where(m => !m.IsDeleted)));

            //Languages
            CreateMap<Language, LanguageDto>();

            //News letter
            CreateMap<NewsletterSubscription, NewsLetterDto>().ReverseMap();

            //Message
            CreateMap<Message, MessageCenterDto>().ReverseMap();
            CreateMap<Message, AddReplyDto>().ReverseMap();

            //Footer :
            //ContactInfo
            CreateMap<ContactInfo, ContactInfoDto>();

            CreateMap<ContactInfo, AddContactInfoDto>().ReverseMap();

            CreateMap<ContactInfo, UpdateContactInfoDto>().ReverseMap();

            //Vacancy 
            CreateMap<Vacancy, VacancyDto>().ReverseMap();
            CreateMap<Vacancy, UpdateVacancyDto>().ReverseMap();

            //QuickLink
            CreateMap<QuickLink, QuickLinkDto>();

            CreateMap<QuickLink, AddQuickLinkDto>().ReverseMap();
            CreateMap<QuickLink, QuickLinkDto>().ReverseMap();

            CreateMap<QuickLink, UpdateQuickLinkDto>().ReverseMap();

            //tenders
            CreateMap<Tender, TendersDto>().ReverseMap();

            CreateMap<Tender, UpdateTendersDto>().ReverseMap();


            //Legal
            CreateMap<Legal, LegalDto>().ReverseMap();
            CreateMap<Legal, UpdateLegalDto>().ReverseMap();

            //CreateMap<NewsAndUpdate, NewsAndUpdatesDto>().ReverseMap();
            CreateMap<NewsAndUpdate, NewsAndUpdatesDto>()
    .ForMember(dest => dest.LanguageName, opt => opt.MapFrom(src => src.Language.Name))
    .ReverseMap()
    .ForMember(dest => dest.Language, opt => opt.Ignore());
            CreateMap<NewsAndUpdate, CreateNewsAndUpdatesDto>().ReverseMap();

            CreateMap<Case, CaseDto>().ReverseMap();
            CreateMap<Case, CaseWithIdDto>().ReverseMap();
            //MultiMedia
            CreateMap<Multimedium, GetMultimediaDto>()
    .ForMember(dest => dest.LanguageName, opt => opt.MapFrom(src => src.Language.Name));

            CreateMap<Multimedium, AddMultimediaDto>().ReverseMap();
            CreateMap<Multimedium, UpdateMultimediaDto>().ReverseMap();
            CreateMap<Publication, GetPublicationDto>();
            CreateMap<Publication, PublicationDto>().ReverseMap();



            //Header
            CreateMap<CourtInformation, HeaderDto>().ReverseMap();
            CreateMap<CourtInformation, AddHeaderDto>().ReverseMap();
            CreateMap<CourtInformation, UpdateHeaderDto>().ReverseMap();

            //FAQ
            CreateMap<FAQ, FAQDto>().ReverseMap();
            CreateMap<FAQ, UpdateFaqDto>().ReverseMap();

            CreateMap<BrowseCase, BrowseCaseDto>().ReverseMap();


            //Structure of court 
            CreateMap<StructureContent, GetAllStructureContentDto>();
            CreateMap<StructureContent, AddStructureContentDto>().ReverseMap();
            CreateMap<StructureContent, UpdateStructureContentDto>().ReverseMap();
            CreateMap<StructureContent, GetContentByStrucutreContentParentIdDto>().ReverseMap();

            //Organogram and Causelist

            CreateMap<CauseOrganogram, CauseOrganogramDto>().ReverseMap();
            CreateMap<CauseOrganogram, AddCauseOrganogramDto>().ReverseMap();
            CreateMap<CauseOrganogram, UpdateCauseOrganogramDto>().ReverseMap();

            //Judge
            CreateMap<Judge, JudgeDto>().ReverseMap();
            CreateMap<Judge, AddJudgeDto>().ReverseMap();
            CreateMap<Judge, UpdateJudgeDto>().ReverseMap();


            //Notice Of Registration
            CreateMap<NoticeRegistration, NoticeOfRegistrationDto>();
            CreateMap<NoticeRegistration, AddNoticeOfRegistrationDto>().ReverseMap();
            CreateMap<NoticeRegistration, UpdateNoticeOfRegistrationDto>().ReverseMap();

            //LegalResource

            CreateMap<LegalResource, LegalResourceDto>().ReverseMap();
            CreateMap<LegalResource, AddLegalResourceDto>().ReverseMap();
            CreateMap<LegalResource, UpdateLegalResourceDto>().ReverseMap();

            //Events
            CreateMap<Event, GetAllEventByEventTypeDto>();
            CreateMap<Event, GetEventByIdDto>();
            CreateMap<Event, AddEventDto>().ReverseMap();
            CreateMap<Event, UpdateEventDto>().ReverseMap();

            //Roles
            CreateMap<Role, AddRoleDto>().ReverseMap();
            CreateMap<Role,GetRoleDto>().ReverseMap();
            CreateMap<Role,UpdateRoleDto>().ReverseMap();

            //AdminUser
            CreateMap<AdminUser, GetAllAdminUserDto>().ReverseMap();
            CreateMap<AdminUser,GetAdminUserByIdDto>().ReverseMap();
            CreateMap<AdminUser,CreateAdminUserDto>().ReverseMap();
            CreateMap<AdminUser,UpdateAdminUserDto>().ReverseMap();
            //UserRole
            CreateMap<UserRole,GetAllUserRoleDto>().ReverseMap();
            CreateMap<UserRole, AddUserRoleDto>().ReverseMap();
            CreateMap<UserRole, CreateAdminUserDto>().ReverseMap();
            CreateMap<UserRole, UpdateUserRoleDto>().ReverseMap();
            //Permissions
            CreateMap<Permission, GetAllPermissionDto>();
            CreateMap<Permission, AddPermissionDto>().ReverseMap();
            CreateMap<Permission, UpdatePermissionDto>().ReverseMap();
            CreateMap<Permission, GetPermissionByRoleIdAndModuleNameDto>().ReverseMap();
            //RolePermission
            CreateMap<RolePermission, GetAllRolePermissionDto>()
    .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.RoleName))
    .ForMember(dest => dest.ModuleName, opt => opt.MapFrom(src => src.Permission.ModuleName))
    .ForMember(dest => dest.IsView, opt => opt.MapFrom(src => src.Permission.IsView))
    .ForMember(dest => dest.IsAdd, opt => opt.MapFrom(src => src.Permission.IsAdd))
    .ForMember(dest => dest.IsUpdate, opt => opt.MapFrom(src => src.Permission.IsUpdate))
    .ForMember(dest => dest.IsDelete, opt => opt.MapFrom(src => src.Permission.IsDelete))
    .ForMember(dest => dest.UserName, opt => opt.MapFrom(
    src => src.Role.UserRoles.FirstOrDefault().User.UserName ));// ✅ Add this line


            CreateMap<RolePermission, AddRolePermissionDto>().ReverseMap();
            CreateMap<RolePermission, UpdateRolePermissionDto>().ReverseMap();


        }
    }
}
