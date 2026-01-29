using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RolePermissions.Command.DeleteRolePermission
{
    public class DeleteRolePermissionCommandHandler : IRequestHandler<DeleteRolePermissionCommand, bool>
    {
        private readonly IMapper _mapper;
        private readonly IRolePermissionRepository _rolePermissionRepository;
        public DeleteRolePermissionCommandHandler(IMapper mapper, IRolePermissionRepository rolePermissionRepository)
        {
            _rolePermissionRepository = rolePermissionRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(DeleteRolePermissionCommand request, CancellationToken cancellationToken)
        {
            var getContent = await _rolePermissionRepository.GetRolePermissionByIdAsync(request.rolePermissionId);
            if (getContent != null)
            {
                var result = await _rolePermissionRepository.DeleteRolePermissionAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
