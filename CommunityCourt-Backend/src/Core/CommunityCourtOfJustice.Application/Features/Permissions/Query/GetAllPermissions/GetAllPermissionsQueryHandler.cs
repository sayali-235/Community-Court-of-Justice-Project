using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Permissions.Query.GetAllPermissions
{
    public class GetAllPermissionsQueryHandler : IRequestHandler<GetAllPermissionsQuery, IEnumerable<GetAllPermissionDto>>
    {
        private readonly IMapper _mapper;
        private readonly IPermissionRepository _permissionRepository;
        public GetAllPermissionsQueryHandler(IMapper mapper, IPermissionRepository permissionRepository)
        {
            _mapper = mapper;
            _permissionRepository = permissionRepository;
        }
        public async Task<IEnumerable<GetAllPermissionDto>> Handle(GetAllPermissionsQuery request, CancellationToken cancellationToken)
        {
            var allContent = await _permissionRepository.GetAllPermissionAsync(request);
            if (allContent == null)
            {
                throw new Exception("Content not found");
            }
            var contents = _mapper.Map<IEnumerable<GetAllPermissionDto>>(allContent);
            return contents;
        }
    }
}
