using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using CommunityCourtOfJustice.Application.Dtos.RolePermissionDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RolePermissions.Command.UpdateRolePermission
{
    public record UpdateRolePermissionCommand(int rolePermissionId, UpdateRolePermissionDto updateRolePermissionDto) : IRequest<UpdateRolePermissionDto>;
}
