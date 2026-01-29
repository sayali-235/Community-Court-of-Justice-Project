using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Permissions.Query.GetPermissionById
{
    public record GetPermissionByIdQuery(int permissionId): IRequest<GetAllPermissionDto>;
}
