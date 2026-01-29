using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Permissions.Command.AddPermission
{
    public record AddPermissionCommand(List<AddPermissionDto> addPermissionDto) : IRequest<List<AddPermissionDto>>;
}
