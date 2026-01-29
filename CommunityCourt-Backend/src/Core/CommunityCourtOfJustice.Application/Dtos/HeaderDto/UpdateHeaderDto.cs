using Microsoft.AspNetCore.Http;

namespace CommunityCourtOfJustice.Application.Dtos.HeaderDto {
    public class UpdateHeaderDto {

        public IFormFile? Logo {
            get; set;
        }

        public string? LogoPath {
            get; set;
        }

        public int LanguageId {
            get; set;
        }
        public string CourtInfo { get; set; } = null!;

        public DateTime? UpdatedAt { get; set; } = DateTime.Now;

        public int? UpdatedBy { get; set; } = 1;

    }
}
