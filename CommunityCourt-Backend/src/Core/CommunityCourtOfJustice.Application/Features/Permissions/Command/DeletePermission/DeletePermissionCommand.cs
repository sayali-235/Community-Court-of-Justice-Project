using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Permissions.Command.DeletePermission
{
    public record DeletePermissionCommand(int permissionId) : IRequest<bool>;
}
