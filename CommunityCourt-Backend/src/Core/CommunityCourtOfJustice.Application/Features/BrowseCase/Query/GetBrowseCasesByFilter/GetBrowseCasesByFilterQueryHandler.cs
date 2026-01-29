using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto;
using CommunityCourtOfJustice.Application.Dtos.Case;
using CommunityCourtOfJustice.Application.Features.Case.Query.GetAllCases;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.BrowseCase.Query.GetBrowseCasesByFilter
{
    public class GetBrowseCasesByFilterQueryHandler : IRequestHandler<GetBrowseCasesByFilterQuery, List<CaseDto>>
    {
        private readonly ICaseRepository _caseRepository;
        private readonly IMapper _mapper;

        public GetBrowseCasesByFilterQueryHandler(ICaseRepository caseRepository, IMapper mapper)
        {
            _caseRepository = caseRepository;
            _mapper = mapper;
        }

        public async Task<List<CaseDto>> Handle(GetBrowseCasesByFilterQuery request, CancellationToken cancellationToken)
        {
            var filter = request.Filter;

            //// Get all cases (already filtered for soft delete in repo)
            //var cases = (await _caseRepository.GetAllCasesAsync()).ToList();

            ////var cases = (await _caseRepository.GetAllCasesAsync(GetAllCasesQuery request, CancellationToken cancellationToken)).ToList();

            //// Apply filters
            //if (!string.IsNullOrWhiteSpace(filter.Country))
            //    cases = cases.Where(c => c.Country == filter.Country).ToList();

            //if (filter.LanguageId.HasValue)
            //    cases = cases.Where(c => c.LanguageId == filter.LanguageId.Value).ToList();

            //if (!string.IsNullOrWhiteSpace(filter.NatureOfCase))
            //    cases = cases.Where(c => c.NatureOfCase == filter.NatureOfCase).ToList();

            //if (filter.LodgementDateFrom.HasValue)
            //    cases = cases.Where(c => c.FiledDate >= DateOnly.FromDateTime(filter.LodgementDateFrom.Value)).ToList();

            //if (filter.LodgementDateTo.HasValue)
            //    cases = cases.Where(c => c.FiledDate <= DateOnly.FromDateTime(filter.LodgementDateTo.Value)).ToList();

            //if (!string.IsNullOrWhiteSpace(filter.JudgeRapporteur))
            //    cases = cases.Where(c => c.JudgeRapporteur == filter.JudgeRapporteur).ToList();

            //if (!string.IsNullOrWhiteSpace(filter.SearchKeyword))
            //{
            //    var keyword = filter.SearchKeyword.ToLower();
            //    cases = cases.Where(c =>
            //        (!string.IsNullOrEmpty(c.LegalIssues) && c.LegalIssues.ToLower().Contains(keyword)) ||
            //        (!string.IsNullOrEmpty(c.PartiesInvolved) && c.PartiesInvolved.ToLower().Contains(keyword))
            //    ).ToList();
            //}

            //// Map the filtered result to DTOs
            //var result = _mapper.Map<List<CaseDto>>(cases);
            //return result;

            // Call the repository using the expected parameters
            var getAllCasesQuery = new GetAllCasesQuery(); // If needed, populate properties
            var cases = (await _caseRepository.GetAllCasesAsync(getAllCasesQuery, cancellationToken)).ToList();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(filter.Country))
                cases = cases.Where(c => c.Country == filter.Country).ToList();

            if (filter.LanguageId.HasValue)
                cases = cases.Where(c => c.LanguageId == filter.LanguageId.Value).ToList();

            if (!string.IsNullOrWhiteSpace(filter.NatureOfCase))
                cases = cases.Where(c => c.NatureOfCase == filter.NatureOfCase).ToList();

            if (filter.LodgementDateFrom.HasValue)
                cases = cases.Where(c => c.FiledDate >= DateOnly.FromDateTime(filter.LodgementDateFrom.Value)).ToList();

            if (filter.LodgementDateTo.HasValue)
                cases = cases.Where(c => c.FiledDate <= DateOnly.FromDateTime(filter.LodgementDateTo.Value)).ToList();

            if (!string.IsNullOrWhiteSpace(filter.JudgeRapporteur))
                cases = cases.Where(c => c.JudgeRapporteur == filter.JudgeRapporteur).ToList();

            if (!string.IsNullOrWhiteSpace(filter.SearchKeyword))
            {
                var keyword = filter.SearchKeyword.ToLower();
                cases = cases.Where(c =>
                    (!string.IsNullOrEmpty(c.LegalIssues) && c.LegalIssues.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(c.PartiesInvolved) && c.PartiesInvolved.ToLower().Contains(keyword))
                ).ToList();
            }

            // Map to DTOs
            return _mapper.Map<List<CaseDto>>(cases);
        }
    }
}
