using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.RolePermissionDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RolePermissions.Query.GetRolePermissionById
{
    public class GetRolePermissionByIdQueryHandler : IRequestHandler<GetRolePermissionByIdQuery, GetAllRolePermissionDto>
    {
        readonly IMapper _mapper;
        readonly IRolePermissionRepository _rolePermissionRepository;
        public GetRolePermissionByIdQueryHandler(IMapper mapper, IRolePermissionRepository rolePermissionRepository)
        {
            _mapper = mapper;
            _rolePermissionRepository = rolePermissionRepository ;
        }

        public async Task<GetAllRolePermissionDto> Handle(GetRolePermissionByIdQuery request, CancellationToken cancellationToken)
        {
            var content = await _rolePermissionRepository.GetRolePermissionByIdAsync(request.rolePermissionId);
            if (content == null)
            {
                throw new Exception("No Permission found");
            }
            var getContents = _mapper.Map<GetAllRolePermissionDto>(content);
            return getContents;
        }
    }
}
