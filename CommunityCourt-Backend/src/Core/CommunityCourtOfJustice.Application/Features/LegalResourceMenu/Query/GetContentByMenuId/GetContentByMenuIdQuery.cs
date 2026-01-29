using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.LegalResourceDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.LegalResourceMenu.Query.GetContentByMenuId
{
    public record GetContentByMenuIdQuery(int  menuId):IRequest<IEnumerable<LegalResourceDto>>
    {
        public int? LanguageId { get; set; }
        public string? Title { get; set; }
        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }
    }
     
}
