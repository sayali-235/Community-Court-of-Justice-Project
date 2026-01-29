using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Permissions.Command.AddPermission
{
    public class AddPermissionCommandHandler : IRequestHandler<AddPermissionCommand, List<AddPermissionDto>>
    {
        private readonly IMapper _mapper;
        private readonly IPermissionRepository _permissionRepository;

        public AddPermissionCommandHandler(IPermissionRepository permissionRepository, IMapper mapper)
        {
            _mapper = mapper;
            _permissionRepository = permissionRepository;
        }

        public async Task<List<AddPermissionDto>> Handle(AddPermissionCommand request, CancellationToken cancellationToken)
        {
            // Map list of DTOs to list of domain entities
            var permissions = _mapper.Map<List<Permission>>(request.addPermissionDto);

            // Add them using the bulk insert method
            var addedPermissions = await _permissionRepository.AddPermissionsAsync(permissions);

            // Map back to DTOs (if needed)
            var addedDtos = _mapper.Map<List<AddPermissionDto>>(addedPermissions);

            return addedDtos;
        }
    }

}
