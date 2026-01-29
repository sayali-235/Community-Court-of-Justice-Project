using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RoleMenu.Command.AddRole
{
    public class AddRoleCommandHandler:IRequestHandler<AddRoleCommand, AddRoleDto>
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _roleRepository;
        public AddRoleCommandHandler(IRoleRepository roleRepository,IMapper mapper)
        {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }

        public async Task<AddRoleDto> Handle(AddRoleCommand request, CancellationToken cancellationToken)
        { 
            var result = new Role();
            _mapper.Map(request.addroleDto, result);
            var addedRole=await _roleRepository.AddRoleAsync(result);
            return request.addroleDto;
        }
    }
}
