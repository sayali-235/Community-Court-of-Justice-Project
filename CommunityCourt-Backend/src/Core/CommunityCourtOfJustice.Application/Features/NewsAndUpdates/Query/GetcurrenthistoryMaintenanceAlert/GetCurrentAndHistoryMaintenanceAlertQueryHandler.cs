using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetNewsAndUpdatesByType;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetcurrenthistoryMaintenanceAlert
{
    public class GetCurrentAndHistoryMaintenanceAlertQueryHandler : IRequestHandler<GetCurrentAndHistoryMaintenanceAlertQuery, GetCurrentAndHistoryMaintenanceAlertResponse>
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public GetCurrentAndHistoryMaintenanceAlertQueryHandler(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        public async Task<GetCurrentAndHistoryMaintenanceAlertResponse> Handle(
            GetCurrentAndHistoryMaintenanceAlertQuery request,
            CancellationToken cancellationToken)
        {
            // Step 1: Use mediator to fetch all items of type "maintenance_alert"
            var newsEntities = await _mediator.Send(new GetNewsAndUpdatesByTypeQuery("maintenance_alert"), cancellationToken);

            // Step 2: Map entities to DTOs
            var mappedDtos = _mapper.Map<List<NewsAndUpdatesDto>>(newsEntities);

            // Step 3: Split into current and history based on MaintenanceAlertEndDate
            var now = DateTime.UtcNow;

            var currentAlerts = mappedDtos
                .Where(alert => alert.MaintenanceAlertEndDate.HasValue && alert.MaintenanceAlertEndDate > now)
                .ToList();

            var historyAlerts = mappedDtos
                .Where(alert => alert.MaintenanceAlertEndDate.HasValue && alert.MaintenanceAlertEndDate <= now)
                .ToList();

            // Step 4: Return the response record
            return new GetCurrentAndHistoryMaintenanceAlertResponse(CurrentAlerts: currentAlerts, HistoryAlerts: historyAlerts);
        }
    }
}
