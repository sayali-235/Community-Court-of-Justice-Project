using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Legals.Query.GetAllLegal
{
    public record GetAllLegalQuery() : IRequest<IEnumerable<LegalDto>>
    {
        public int? LegalId { get; set; }

        public string? Title { get; set; } = null!;

        public string? Url { get; set; }

        public int? LanguageId { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }
}
