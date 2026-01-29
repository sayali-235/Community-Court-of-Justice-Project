using CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.FAQs.Command.UpdateFAQ
{
    public record UpdateFAQCommand(int faqId,UpdateFaqDto updateFAQDto) : IRequest<UpdateFaqDto>;
}
