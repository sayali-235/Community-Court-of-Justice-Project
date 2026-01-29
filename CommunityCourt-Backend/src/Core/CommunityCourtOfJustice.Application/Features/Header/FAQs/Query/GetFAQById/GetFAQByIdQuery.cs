using CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.FAQs.Query.GetFAQById
{
    public record GetFAQByIdQuery(int faqId) : IRequest<FAQDto>;
}
