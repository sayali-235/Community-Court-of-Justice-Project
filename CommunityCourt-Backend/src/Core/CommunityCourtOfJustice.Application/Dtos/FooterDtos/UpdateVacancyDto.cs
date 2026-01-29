using Microsoft.AspNetCore.Http;

namespace CommunityCourtOfJustice.Application.Dtos.FooterDtos {
    public class UpdateVacancyDto {
        public int VacancyId {
            get; set;
        }
        public string? Title {
            get; set;
        }
        public string? Content {
            get; set;
        }
        public string? Details {
            get; set;
        }
        public string? ImageUrl {
            get; set;
        }
        public IFormFile? Image {
            get; set;
        }
        public int LanguageId {
            get; set;
        }
        public DateTime? UpdatedAt { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; } = 1;
    }
}
