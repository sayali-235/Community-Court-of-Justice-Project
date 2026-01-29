using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.LanguagesDto;

namespace CommunityCourtOfJustice.Application.Dtos.HeaderDto {
    public class HeaderDto {
        public int CourtInfoId {
            get; set;
        }
        public string LogoPath {
            get; set;
        } = null;

        public int LanguageId {
            get; set;
        }
        public string CourtInfo { get; set; } = null!;

        public LanguageDto Language { get; set; } = null!;

    }

}
