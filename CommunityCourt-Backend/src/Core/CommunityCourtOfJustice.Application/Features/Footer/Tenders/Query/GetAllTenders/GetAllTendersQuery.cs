using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Tenders.Query.GetAllTenders {
    public record GetAllTendersQuery() : IRequest<IEnumerable<TendersDto>> {
        public int? TenderId {
            get; set;
        }

        public string? Title { get; set; } = null!;

        public string? Content {
            get; set;
        }

        public string? Details {
            get; set;
        }

        public string? ImageUrl {
            get; set;
        }

        public string? PdfLink {
            get; set;
        }

        public DateOnly? DatePosted {
            get; set;
        }

        public DateOnly? IssueDate {
            get; set;
        }

        public DateOnly? SubmissionDate {
            get; set;
        }

        public int? LanguageId {
            get; set;
        }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }
}
