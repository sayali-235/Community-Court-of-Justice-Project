using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Permissions.Command.DeletePermission
{
    public class DeletePermissionCommandHandler : IRequestHandler<DeletePermissionCommand, bool>
    {
        private readonly IMapper _mapper;
        private readonly IPermissionRepository _permissionRepository;
        public DeletePermissionCommandHandler(IMapper mapper, IPermissionRepository permissionRepository)
        {
            _permissionRepository = permissionRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
        {
            var getContent = await _permissionRepository.GetPermissionByIdAsync(request.permissionId);
            if (getContent != null)
            {
                var result = await _permissionRepository.DeletePermissionAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
