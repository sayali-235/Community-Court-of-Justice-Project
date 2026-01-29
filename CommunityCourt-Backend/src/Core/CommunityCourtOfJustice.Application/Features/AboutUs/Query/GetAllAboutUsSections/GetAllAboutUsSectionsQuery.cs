using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAllAboutUsSections
{
    public record GetAllAboutUsSectionsQuery() : IRequest<IEnumerable<GetAllAboutUsSectionDto>>;
}
