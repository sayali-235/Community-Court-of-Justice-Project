using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Permissions.Query.GetPermissionById
{
    public class GetPermissionByIdQueryHandler : IRequestHandler<GetPermissionByIdQuery, GetAllPermissionDto>
    {
        readonly IMapper _mapper;
        readonly IPermissionRepository _permissionRepository;
        public GetPermissionByIdQueryHandler(IMapper mapper, IPermissionRepository permissionRepository)
        {
            _mapper = mapper;
            _permissionRepository = permissionRepository;
        }

        public async Task<GetAllPermissionDto> Handle(GetPermissionByIdQuery request, CancellationToken cancellationToken)
        {
            var content = await _permissionRepository.GetPermissionByIdAsync(request.permissionId);
            if (content == null)
            {
                throw new Exception("permission not found");
            }
            var getContents = _mapper.Map<GetAllPermissionDto>(content);
            return getContents;
        }
    }
}
