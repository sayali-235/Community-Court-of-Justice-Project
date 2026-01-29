using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.UserDownloadMediaLog.Command.AddDownloadMediaLog
{
    public class AddDownloadMediaLogCommandHandler : IRequestHandler<AddDownloadMediaLogCommand, DownloadMediaLog>
    {
        private readonly IDownloadMediaLogRepository _mediaLogRepository;
        public AddDownloadMediaLogCommandHandler(IDownloadMediaLogRepository mediaLogRepository)
        {
            _mediaLogRepository = mediaLogRepository;
        }
        public Task<DownloadMediaLog> Handle(AddDownloadMediaLogCommand request, CancellationToken cancellationToken)
        {
            return _mediaLogRepository.AddDownloadMediaLogAsync(request.downloadMediaLog);
        }
    }
}
