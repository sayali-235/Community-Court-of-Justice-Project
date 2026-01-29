using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Permissions.Command.UpdatePermission
{
    public record UpdatePermissionCommand(List<UpdatePermissionDto> updatePermissionDto) : IRequest<List<UpdatePermissionDto>>;
}
