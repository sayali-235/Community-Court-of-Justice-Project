using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.UserRoleDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.UserRoleMenu.Command.AddUserRole
{
    public class AddUserRoleCommandHandler : IRequestHandler<AddUserRoleCommand, AddUserRoleDto>
    {
        private readonly IMapper _mapper;
        private readonly IUserRoleRepository _userRoleRepository;
        public AddUserRoleCommandHandler(IMapper mapper,IUserRoleRepository userRoleRepository)
        {
            _mapper = mapper;
            _userRoleRepository = userRoleRepository;
        }
        public async Task<AddUserRoleDto> Handle(AddUserRoleCommand request, CancellationToken cancellationToken)
        { 
            var result = new UserRole();
            _mapper.Map(request.addUserRole, result);
            var addedUserRole = await _userRoleRepository.AddUserRoleAsync(result);
            return request.addUserRole; 
        }
    }
    
}
