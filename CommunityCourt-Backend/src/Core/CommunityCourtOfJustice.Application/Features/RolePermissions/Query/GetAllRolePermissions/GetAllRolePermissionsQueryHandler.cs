using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using CommunityCourtOfJustice.Application.Dtos.RolePermissionDto;
using CommunityCourtOfJustice.Application.Features.RoleMenu.Query.GetAllRoles;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RolePermissions.Query.GetAllRolePermissions
{
    public class GetAllRolePermissionsQueryHandler : IRequestHandler<GetAllRolePermissionsQuery, IEnumerable<GetAllRolePermissionDto>>
    {
        private readonly IMapper _mapper;
        private readonly IRolePermissionRepository _rolePermissionRepository;
        public GetAllRolePermissionsQueryHandler(IMapper mapper, IRolePermissionRepository rolePermissionRepository)
        {
            _mapper = mapper;
            _rolePermissionRepository = rolePermissionRepository;
        }
        public async Task<IEnumerable<GetAllRolePermissionDto>> Handle(GetAllRolePermissionsQuery request, CancellationToken cancellationToken)
        {
            var allContent = await _rolePermissionRepository.GetAllRolePermissionAsync();
            if (allContent == null)
            {
                throw new Exception("Content not found");
            }
            var contents = _mapper.Map<IEnumerable<GetAllRolePermissionDto>>(allContent);
            return contents;
        }
    }
}
