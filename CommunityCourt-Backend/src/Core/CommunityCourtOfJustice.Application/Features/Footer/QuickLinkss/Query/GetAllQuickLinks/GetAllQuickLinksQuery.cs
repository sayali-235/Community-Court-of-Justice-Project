using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Query.GetAllQuickLinks
{
   public record GetAllQuickLinksQuery() : IRequest<IEnumerable<QuickLinkDto>>
   {
      public int? QuickLinkId { get; set; }

      public string? Title { get; set; }

      public string? Url { get; set; }

      public int? LanguageId { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }

}
