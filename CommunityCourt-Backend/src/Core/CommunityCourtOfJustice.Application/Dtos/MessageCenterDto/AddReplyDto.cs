using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.MessageCenterDto
{
    public class AddReplyDto
    {
        public int MessageId { get; set; }
        public string? Name { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? Email { get; set; } = null!;
        public string MessageContent { get; set; } = null!;
    }
}
