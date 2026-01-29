using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RoleMenu.Command.DeleteRole
{
    public class DeleteRoleCommandHandler:IRequestHandler<DeleteRoleCommand,bool>
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _roleRepository;
        public DeleteRoleCommandHandler(IMapper mapper,IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        { 
            var getContent = await _roleRepository.GetRoleByIdAsync(request.roleId);
            if (getContent != null)
            {
                var result = await _roleRepository.DeleteRoleAsync(getContent);
                return result;  
            }
            return false;
        }
    }
}
