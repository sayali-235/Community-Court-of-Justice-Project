using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetNewsAndUpdatesByType
{
    public record GetNewsAndUpdatesByTypeQuery(string Type) : IRequest<List<NewsAndUpdatesDto>>;
}
