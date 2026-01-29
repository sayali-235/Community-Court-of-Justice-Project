using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetcurrenthistoryMaintenanceAlert
{
    public record GetCurrentAndHistoryMaintenanceAlertQuery()
        : IRequest<GetCurrentAndHistoryMaintenanceAlertResponse>;

    public record GetCurrentAndHistoryMaintenanceAlertResponse(
        List<NewsAndUpdatesDto> CurrentAlerts,
        List<NewsAndUpdatesDto> HistoryAlerts
    );
}
