using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto;
namespace CommunityCourtOfJustice.Application.Features.BrowseCase.Query.GetAllBrowseCases
{
    //public record GetAllBrowseCasesQuery: IRequest<List<BrowseCaseDto>>;


    public record GetAllBrowseCasesQuery : IRequest<List<BrowseCaseDto>>
    {
        public string? Country { get; set; }              // Country field
        public int? LanguageId { get; set; }    // Foreign key to Language table

        public string? JudgeRapporteur { get; set; }      // JudgeRapporteur field

        public string? NatureOfCase { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }

    }

}
