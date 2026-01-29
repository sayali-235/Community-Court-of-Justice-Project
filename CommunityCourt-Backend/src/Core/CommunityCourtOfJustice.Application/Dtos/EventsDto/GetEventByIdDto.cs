using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.EventsDto
{
    public class GetEventByIdDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public int Case_Id { get; set; }

        public int LanguageId { get; set; }

        public string Event_Type { get; set; } = null!;
        public DateTime? EventDate { get; set; }

        public string? FileUrl { get; set; }    
    }
}
