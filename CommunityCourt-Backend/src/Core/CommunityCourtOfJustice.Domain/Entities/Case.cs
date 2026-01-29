namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class Case
    {
        public int Id { get; set; } 

        public string? Title { get; set; }

        public string? CaseNumber { get; set; }

        public DateOnly? FiledDate { get; set; }

        public string? NatureOfCase { get; set; }

        public string? Status { get; set; }

        public DateOnly? DecisionDate { get; set; }

        public int LanguageId { get; set; }  // Changed from string? Language

        public string? Country { get; set; }

        public string? JudgeRapporteur { get; set; }

        public string? LegalIssues { get; set; }

        public string? SuitNumber { get; set; }


        public string? PartiesInvolved { get; set; }

        public string? DocumentPath { get; set; }
        public string? DecisionNumber { get; set; }
        public string ? TypeofDecision { get; set; }


        public string? PartyName { get; set; }

        public DateOnly? CreatedAt { get; set; }= DateOnly.FromDateTime(DateTime.Now);

        public int CreatedBy { get; set; } = 1;

        public DateOnly? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }

        public string? JudicialNumber { get; set; }

        public string? Content { get; set; }

        public DateTime? DeletedAt { get; set; }

        public int? DeletedBy { get; set; }

        public virtual AdminUser? DeletedByNavigation { get; set; }
        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual ICollection<Event> Events { get; set; } = new List<Event>();


        public virtual AdminUser? UpdatedByNavigation { get; set; }

        public virtual Language Language { get; set; } = null!;
    }
}
