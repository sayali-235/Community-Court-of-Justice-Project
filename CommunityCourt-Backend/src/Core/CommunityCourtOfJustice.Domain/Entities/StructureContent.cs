using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class StructureContent
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Content { get; set; }

        public int LanguageId { get; set; }

        public string? ImagePath { get; set; }

        public string? PlanningMonitoringAndInformation { get; set; }

        public string? CommunicationAndInformation { get; set; }
        public int?StructureContentParentId { get; set; }
        public string ? PageUrl {  get; set; }
        public DateTime CreatedAt { get; set; }

        public int CreatedBy { get; set; } 

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt {  get; set; }
        public int? DeletedBy { get; set; }
        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual Language? Language { get; set; }

        public virtual AdminUser? UpdatedByNavigation { get; set; }
        public virtual AdminUser? DeletedByNavigation { get; set; }
    }
}
