using CommunityCourtOfJustice.Application.Dtos.RolePermissionDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RolePermissions.Query.GetRolePermissionById
{
    public record GetRolePermissionByIdQuery(int rolePermissionId) : IRequest<GetAllRolePermissionDto>;
}
