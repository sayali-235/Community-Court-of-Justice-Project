using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.LanguagesDto;

namespace CommunityCourtOfJustice.Application.Dtos.FooterDtos
{
    public class AddQuickLinkDto
    {
        public int? QuickLinkId
        {
            get; set;
        }

        public string? Title
        {
            get; set;
        }

        public string? Url
        {
            get; set;
        }

        public int LanguageId
        {
            get; set;
        }
    }
}
