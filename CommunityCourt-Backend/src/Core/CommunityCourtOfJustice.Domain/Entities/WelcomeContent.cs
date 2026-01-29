using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Domain.Entities
{
    public class WelcomeContent
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content {  get; set; }
        public string ImagePath {  get; set; }
        public int LanguageId {  get; set; }
        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int CreatedBy { get; set; } = 1;

        public int? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }
        public bool IsDeleted { get; set; }
        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual Language Language { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation { get; set; }
        public virtual AdminUser? DeletedByNavigation { get; set; }
    }
}
