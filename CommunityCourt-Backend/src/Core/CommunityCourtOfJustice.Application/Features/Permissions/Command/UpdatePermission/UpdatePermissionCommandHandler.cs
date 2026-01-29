using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Permissions.Command.UpdatePermission
{
    public class UpdatePermissionCommandHandler : IRequestHandler<UpdatePermissionCommand, List<UpdatePermissionDto>>
    {
        private readonly IMapper _mapper;
        private readonly IPermissionRepository _permissionRepository;

        public UpdatePermissionCommandHandler(IMapper mapper, IPermissionRepository permissionRepository)
        {
            _mapper = mapper;
            _permissionRepository = permissionRepository;
        }

        public async Task<List<UpdatePermissionDto>> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
        {
            var updatedList = new List<Permission>();

            foreach (var dto in request.updatePermissionDto)
            {
                var existing = await _permissionRepository.GetPermissionByIdAsync(dto.PermissionId);
                if (existing == null || existing.IsDeleted)
                {
                    throw new Exception($"Permission with ID {dto.PermissionId} not found or deleted.");
                }

                _mapper.Map(dto, existing);
                updatedList.Add(existing);
            }

            var result = await _permissionRepository.UpdatePermissionAsync(updatedList);
            return _mapper.Map<List<UpdatePermissionDto>>(result);
        }
    }
}
