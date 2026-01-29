using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Permissions.Query.GetAllPermissions
{
    public class GetAllPermissionsQuery() : IRequest<IEnumerable<GetAllPermissionDto>>
    {
        public string? ModuleName { get; set; } 
    }
}
