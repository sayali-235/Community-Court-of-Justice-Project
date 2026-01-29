using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentByMenuId
{
    public record GetAboutUsContentByMenuIdQuery(int menuId) : IRequest<IEnumerable<AboutUsDto>>
    {
        public string? Title { get; set; }
        public int? LanguageId { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }

}
