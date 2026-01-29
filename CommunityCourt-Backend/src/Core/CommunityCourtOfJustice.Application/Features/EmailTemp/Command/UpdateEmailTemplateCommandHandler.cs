using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Features.AboutUs.Command.UpdateAboutUsContent;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EmailTemp.Command
{
    public class UpdateEmailTemplateCommandHandler : IRequestHandler<UpdateEmailTemplateCommand, EmailTemplate>
    {
        private readonly IEmailTemplateRepository _emailTemplateRepository;
        private readonly IMapper _mapper;

        public UpdateEmailTemplateCommandHandler(IEmailTemplateRepository emailTemplateRepository, IMapper mapper)
        {
            _emailTemplateRepository = emailTemplateRepository;
            _mapper = mapper;
        }
        public async Task<EmailTemplate> Handle(UpdateEmailTemplateCommand request, CancellationToken cancellationToken)
        {
            var updatedContent = await _emailTemplateRepository.GetEmailTemplateByIdAsync(request.emailTemplateId);
            if (updatedContent == null || updatedContent.IsDeleted == true)
            {
                throw new Exception("content not present");
            }
            updatedContent.Body = request.emailTemplate.Body;
            updatedContent.Subject = request.emailTemplate.Subject;
            updatedContent.Name = request.emailTemplate.Name;

            //_mapper.Map(request.emailTemplate, updatedContent);
            var result = await _emailTemplateRepository.UpdateEmailTemplateAsync(updatedContent);
            return request.emailTemplate;
        }
    }
}
