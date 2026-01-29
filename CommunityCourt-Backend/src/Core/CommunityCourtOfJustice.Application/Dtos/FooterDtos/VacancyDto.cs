using CommunityCourtOfJustice.Application.Dtos.LanguagesDto;
using Microsoft.AspNetCore.Http;

namespace CommunityCourtOfJustice.Application.Dtos.FooterDtos
{
    public class VacancyDto
    {
        public int VacancyId
        {
            get; set;
        }

        public string Title { get; set; } = null!;

        public string? Content
        {
            get; set;
        }

        public string? Details
        {
            get; set;
        }

        public string? ImageUrl
        {
            get; set;
        }

        public IFormFile? Image
        {
            get; set;
        }

        public int LanguageId
        {
            get; set;
        }

        public DateOnly? PostedDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        public LanguageDto? Language { get; set; } = null!;
    }
}
