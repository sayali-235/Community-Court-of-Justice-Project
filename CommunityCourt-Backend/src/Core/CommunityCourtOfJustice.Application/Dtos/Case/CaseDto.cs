using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace CommunityCourtOfJustice.Application.Dtos.Case
{
    public class CaseDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? CaseNumber { get; set; }
        public DateOnly? FiledDate { get; set; }
        public string? NatureOfCase { get; set; }
        public string? Status { get; set; }
        public DateOnly? DecisionDate { get; set; }

        public string? PartyName { get; set; }
        public int LanguageId { get; set; }
        public string? Country { get; set; }
        public string? JudgeRapporteur { get; set; }
        public string? LegalIssues { get; set; }
        public string? SuitNumber { get; set; }
        public string? PartiesInvolved { get; set; }
        public string? DocumentPath { get; set; }

        public IFormFile? Document { get;set; }
        public DateOnly? CreatedAt { get; set; }
        //public int CreatedBy { get; set; }
        public DateOnly? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
      

        public DateTime? DeletedAt { get; set; }

        public int? DeletedBy { get; set; }

        public string? JudicialNumber { get; set; }

        public string? Content { get; set; }
        public string? DecisionNumber { get; set; }
        public string? TypeofDecision { get; set; }

    }

}
