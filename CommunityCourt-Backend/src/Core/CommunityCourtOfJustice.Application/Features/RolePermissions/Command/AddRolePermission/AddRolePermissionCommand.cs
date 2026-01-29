using CommunityCourtOfJustice.Application.Dtos.RolePermissionDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RolePermissions.Command.AddRolePermission
{
    public record AddRolePermissionCommand(AddRolePermissionDto addRolePermissionDto) : IRequest<AddRolePermissionDto>;
}
