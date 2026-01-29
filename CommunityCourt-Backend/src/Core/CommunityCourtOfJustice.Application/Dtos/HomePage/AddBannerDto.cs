using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Dtos.HomePage
{
    public class AddBannerDto
    {
        public int BannerId { get; set; }

        public string ImagePath { get; set; } = null!;

        public string? BannerText { get; set; }

        public int LanguageId { get; set; }

       
    }
}
