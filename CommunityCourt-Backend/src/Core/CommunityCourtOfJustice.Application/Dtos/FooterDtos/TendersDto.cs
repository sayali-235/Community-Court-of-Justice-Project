using CommunityCourtOfJustice.Application.Dtos.LanguagesDto;
using Microsoft.AspNetCore.Http;

namespace CommunityCourtOfJustice.Application.Dtos.FooterDtos {
    public class TendersDto {
        public int TenderId {
            get; set;
        }

        public string Title {
            get; set;
        }

        public string? Content {
            get; set;
        }

        public string? Details {
            get; set;
        }

        public IFormFile? Image {
            get; set;
        }

        public IFormFile? Pdf {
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

        public int LanguageId {
            get; set;
        }

        public LanguageDto? Language { get; set; } = null!;
    }
}
