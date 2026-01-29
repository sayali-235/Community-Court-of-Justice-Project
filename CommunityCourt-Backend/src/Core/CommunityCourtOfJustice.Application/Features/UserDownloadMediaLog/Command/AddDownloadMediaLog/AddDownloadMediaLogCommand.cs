using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.UserDownloadMediaLog.Command.AddDownloadMediaLog
{
    public record AddDownloadMediaLogCommand(DownloadMediaLog downloadMediaLog) : IRequest<DownloadMediaLog>;
}
