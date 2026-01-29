using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Query.GetAllContactInfo {
    public record GetAllContactInfoQuery() : IRequest<IEnumerable<ContactInfoDto>> {
        public int? ContactInfoId {
            get; set;
        }

        public string? Title {
            get; set;
        }

        public string? Address {
            get; set;
        }

        public string? Email {
            get; set;
        }

        public string? WebsiteLink {
            get; set;
        }
        public int? LanguageId {
            get; set;
        }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }
}
