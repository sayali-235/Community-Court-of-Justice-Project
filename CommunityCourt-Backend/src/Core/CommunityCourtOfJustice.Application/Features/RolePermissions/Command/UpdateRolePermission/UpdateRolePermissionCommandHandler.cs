using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.RolePermissionDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RolePermissions.Command.UpdateRolePermission
{
    public class UpdateRolePermissionCommandHandler : IRequestHandler<UpdateRolePermissionCommand, UpdateRolePermissionDto>
    {
        private readonly IMapper _mapper;
        private readonly IRolePermissionRepository _rolePermissionRepository;
        public UpdateRolePermissionCommandHandler(IMapper mapper, IRolePermissionRepository rolePermissionRepository)
        {
            _mapper = mapper;
            _rolePermissionRepository = rolePermissionRepository;
        }
        public async Task<UpdateRolePermissionDto> Handle(UpdateRolePermissionCommand request, CancellationToken cancellationToken)
        {
            var updatedContent = await _rolePermissionRepository.GetRolePermissionByIdAsync(request.rolePermissionId);
            if (updatedContent == null || updatedContent.IsDeleted == true)
            {
                throw new Exception("No Role Permission Found");
            }
            _mapper.Map(request.updateRolePermissionDto, updatedContent);
            var result = await _rolePermissionRepository.UpdateRolePermissionAsync(updatedContent);
            return request.updateRolePermissionDto;
        }
    }
}
