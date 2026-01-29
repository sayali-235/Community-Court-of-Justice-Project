using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace CommunityCourtOfJustice.Application.Dtos.EventsDto
{
    public class AddEventDto
    {
        //public int Id { get; set; }

        public string Title { get; set; } = null!;

        public int Case_Id { get; set; }

        public int LanguageId { get; set; }
        public int CreatedBy { get; set; } 
        public string Event_Type { get; set; } = null!;
        public DateTime? EventDate { get; set; }

        public IFormFile? File { get; set; } // new

        public string? FileUrl { get; set; }
    }
}
