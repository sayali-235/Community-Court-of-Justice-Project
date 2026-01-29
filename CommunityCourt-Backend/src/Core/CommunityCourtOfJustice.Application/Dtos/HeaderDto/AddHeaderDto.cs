using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace CommunityCourtOfJustice.Application.Dtos.HeaderDto {
    public class AddHeaderDto {
        public IFormFile Logo {
            get; set;
        }

        public string LogoPath {
            get; set;
        } = "";

        public int LanguageId {
            get; set;
        }
        public string CourtInfo { get; set; } = null!;

        public int CreatedBy {
            get; set;
        } = 1;
        public DateTime CreatedAt {
            get; set;
        } = DateTime.Now;
    }
}
