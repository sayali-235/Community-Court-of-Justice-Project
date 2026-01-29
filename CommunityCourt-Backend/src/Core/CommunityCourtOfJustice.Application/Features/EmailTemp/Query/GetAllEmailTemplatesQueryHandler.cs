using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.NewsLetterLogs.Query;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EmailTemp.Query
{
    public class GetAllEmailTemplatesQueryHandler : IRequestHandler<GetAllEmailTemplatesQuery, IEnumerable<EmailTemplate>>
    {
        private readonly IEmailTemplateRepository _emailTemplateRepository;
        private readonly IMapper _mapper;
        public GetAllEmailTemplatesQueryHandler(IEmailTemplateRepository emailTemplateRepository, IMapper mapper)
        {
            _emailTemplateRepository = emailTemplateRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EmailTemplate>> Handle(GetAllEmailTemplatesQuery request, CancellationToken cancellationToken)
        {
            var getemails = await _emailTemplateRepository.GetAllTempatesAsync(request);
            var allemails = _mapper.Map<IEnumerable<EmailTemplate>>(getemails);
            return allemails;
        }
    }


}
