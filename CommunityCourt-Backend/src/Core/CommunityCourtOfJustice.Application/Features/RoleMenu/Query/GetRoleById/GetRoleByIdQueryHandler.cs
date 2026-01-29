using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using CommunityCourtOfJustice.Application.Features.StructureContents.Query.GetStructureContentById;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RoleMenu.Query.GetRoleById
{
    public class GetRoleByIdQueryHandler:IRequestHandler<GetRoleByIdQuery,GetRoleDto>
    { 
        readonly IMapper _mapper;
        readonly IRoleRepository _roleRepository;
        public GetRoleByIdQueryHandler(IMapper mapper,IRoleRepository roleRepository)
        {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }

        public async Task<GetRoleDto> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {
            var content = await _roleRepository.GetRoleByIdAsync(request.roleId);
            if (content == null)
            {
                throw new Exception("Role not found");
            }
            var getContents=_mapper.Map<GetRoleDto>(content);
            return getContents;
        }
    }
}
