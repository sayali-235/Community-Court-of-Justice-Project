using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.FAQs.Command.DeleteFAQ
{
    public record DeleteFAQCommand(int faqId) : IRequest<bool>;
}
