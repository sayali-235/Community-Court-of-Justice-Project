namespace CommunityCourtOfJustice.Domain.Entities {
    public partial class Vacancy {
        public int VacancyId {
            get; set;
        }

        public string Title { get; set; } = null!;

        public string? Content {
            get; set;
        }

        public string? Details {
            get; set;
        }

        public string? ImageUrl {
            get; set;
        }

        public int LanguageId {
            get; set;
        }

        public DateOnly? PostedDate {
            get; set;
        }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt {
            get; set;
        }

        public int CreatedBy { get; set; } = 1;

        public int? UpdatedBy {
            get; set;
        }

        public bool IsDeleted {
            get; set;
        }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedAt {  get; set; }
        public virtual AdminUser CreatedByNavigation { get; set; } = null!;

        public virtual Language Language { get; set; } = null!;

        public virtual AdminUser? UpdatedByNavigation {
            get; set;
        }
        public virtual AdminUser? DeletedByNavigation {  get; set; }
    }
}
