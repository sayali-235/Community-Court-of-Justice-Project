using CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.FAQs.Query.GetAllFAQ
{
    public record GetAllFAQQuery (): IRequest<IEnumerable<FAQDto>>
    {
        public string? Question { get; set; }
        public int? LanguageId { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }
    }
}
