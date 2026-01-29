using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.Query.GetHeader {
    public record GetAllHeaderQuery() : IRequest<IEnumerable<HeaderDto>> {

        public int? LanguageId {
            get; set;
        }
        public string? CourtInfo { get; set; } = null!;

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }


    }
}
