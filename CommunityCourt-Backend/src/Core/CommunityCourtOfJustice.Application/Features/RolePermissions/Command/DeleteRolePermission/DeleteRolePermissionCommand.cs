using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RolePermissions.Command.DeleteRolePermission
{
    public record DeleteRolePermissionCommand(int rolePermissionId) : IRequest<bool>;
}
