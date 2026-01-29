using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.NewsLetterDto
{
    public class NewsLetterDto
    {
        public int? SubscriptionId { get; set; }
        public string? Name { get; set; } = null!;
        public string? Email { get; set; } = null!;
    }
}
