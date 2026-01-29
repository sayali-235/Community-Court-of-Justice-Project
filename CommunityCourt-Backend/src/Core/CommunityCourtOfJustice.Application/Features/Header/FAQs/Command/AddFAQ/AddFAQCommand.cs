using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.FAQs.Command.AddFAQ
{
    public record AddFAQCommand(AddFAQDto addFaqDto) : IRequest<AddFAQDto>;
}
