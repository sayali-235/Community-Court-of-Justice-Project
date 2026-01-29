using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class Message
    {
        public int MessageId { get; set; }

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string MessageContent { get; set; } = null!;

        public int? CreatedBy { get; set; }

            
        public DateTime CreatedAt { get; set; } = DateTime.Now; 

        public int? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }

        public bool IsActive { get; set; }
        public int? ParentMessageId { get; set; }

        public virtual Message? ParentMessage { get; set; }

        public virtual AdminUser? CreatedByNavigation { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }
    }
}