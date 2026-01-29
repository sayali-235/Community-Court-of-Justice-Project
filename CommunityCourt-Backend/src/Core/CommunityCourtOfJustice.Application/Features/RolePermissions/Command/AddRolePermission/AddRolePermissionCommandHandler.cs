using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using CommunityCourtOfJustice.Application.Dtos.RolePermissionDto;
using CommunityCourtOfJustice.Application.Features.RoleMenu.Command.AddRole;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RolePermissions.Command.AddRolePermission
{
    public class AddRolePermissionCommandHandler : IRequestHandler<AddRolePermissionCommand, AddRolePermissionDto>
    {
        private readonly IMapper _mapper;
        private readonly IRolePermissionRepository _rolePermissionRepository;
        public AddRolePermissionCommandHandler(IRolePermissionRepository rolePermissionRepository, IMapper mapper)
        {
            _mapper = mapper;
            _rolePermissionRepository = rolePermissionRepository;
        }

        public async Task<AddRolePermissionDto> Handle(AddRolePermissionCommand request, CancellationToken cancellationToken)
        {
            var result = new RolePermission();
            _mapper.Map(request.addRolePermissionDto, result);
            var addedRole = await _rolePermissionRepository.AddRolePermissionAsync(result);
            return request.addRolePermissionDto;
        }
    }
}
