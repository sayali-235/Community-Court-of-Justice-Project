using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.MessageCenterDto
{
    public class MessageCenterDto
    {
        public int MessageId { get; set; }

        public string Name { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int? ParentMessageId { get; set; }

        public string Email { get; set; } = null!;
        public bool? IsActive { get; set; }

        public string Status => IsActive == true ? "Request" : "Replied";

        public string MessageContent { get; set; } = null!;
    }
}
