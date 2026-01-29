using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Permissions.Query.GetPermissionByRoleIdAndModuleName
{
    public class GetPermissionByRoleIdAndModuleNameQueryHandler : IRequestHandler<GetPermissionByRoleIdAndModuleNameQuery, GetPermissionByRoleIdAndModuleNameDto>
    {
        private readonly IMapper _mapper;
        private readonly IPermissionRepository _permissionRepository;
        public GetPermissionByRoleIdAndModuleNameQueryHandler(IMapper mapper,IPermissionRepository permissionRepository)
        {
            _mapper = mapper;
            _permissionRepository = permissionRepository;
        }
        public async Task<GetPermissionByRoleIdAndModuleNameDto> Handle(GetPermissionByRoleIdAndModuleNameQuery request, CancellationToken cancellationToken)
        { 
            var content = await _permissionRepository.GetPermissionByRoleIdAndModuleName( request.moduleName);
            if (content == null)
            {
                throw new Exception("Permission Not Found");
            }
            var getContents=_mapper.Map<GetPermissionByRoleIdAndModuleNameDto>(content);
            return getContents;
        }
    }
}
