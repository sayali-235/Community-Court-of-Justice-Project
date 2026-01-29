using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Command.UpdateContactInfo
{
    public record UpdateContactInfoCommand(int contactinfoId,UpdateContactInfoDto UpdateContactInfoDto) : IRequest<UpdateContactInfoDto>;
}
