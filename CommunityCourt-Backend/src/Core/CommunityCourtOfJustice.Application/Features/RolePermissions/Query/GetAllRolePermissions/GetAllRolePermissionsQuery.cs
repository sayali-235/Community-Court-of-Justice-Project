using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using CommunityCourtOfJustice.Application.Dtos.RolePermissionDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RolePermissions.Query.GetAllRolePermissions
{
    public class GetAllRolePermissionsQuery() : IRequest<IEnumerable<GetAllRolePermissionDto>>;
}
