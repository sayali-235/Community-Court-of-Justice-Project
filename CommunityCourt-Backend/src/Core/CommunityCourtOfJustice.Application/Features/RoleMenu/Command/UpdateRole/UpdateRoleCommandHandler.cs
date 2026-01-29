using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RoleMenu.Command.UpdateRole
{
    public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, UpdateRoleDto>
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _roleRepository;
        public UpdateRoleCommandHandler(IMapper mapper, IRoleRepository roleRepository)
        {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }
        public async Task<UpdateRoleDto> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        { 
            var updatedContent = await _roleRepository.GetRoleByIdAsync(request.roleId);
            if (updatedContent == null || updatedContent.IsDeleted == true)
            {
                throw new Exception("Role Not Found");
            }
            _mapper.Map(request.updateRoleDto, updatedContent);
            var result = await _roleRepository.UpdateRoleAsync(updatedContent);
            return request.updateRoleDto;
        }
    }
}
