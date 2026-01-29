using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.EmailTemp.Command
{
    public record UpdateEmailTemplateCommand(int emailTemplateId, EmailTemplate emailTemplate) : IRequest<EmailTemplate>;

}
