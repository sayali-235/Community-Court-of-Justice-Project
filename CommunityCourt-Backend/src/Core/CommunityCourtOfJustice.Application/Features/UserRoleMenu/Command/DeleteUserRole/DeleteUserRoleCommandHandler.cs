using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.UserRoleMenu.Command.DeleteUserRole
{
    public class DeleteUserRoleCommandHandler:IRequestHandler<DeleteUserRoleCommand,bool>
    {
        private readonly IMapper _mapper;
        private readonly IUserRoleRepository _userRoleRepository;
        public DeleteUserRoleCommandHandler(IMapper mapper, IUserRoleRepository userRoleRepository)
        {
            _mapper = mapper;
            _userRoleRepository = userRoleRepository;
        }

        public async Task<bool> Handle(DeleteUserRoleCommand request, CancellationToken cancellationToken)
        { 
            var getContent = await _userRoleRepository.GetUserRoleByUserRoleIdAsync(request.userRoleId);
            if (getContent != null)
            {
                var result = await _userRoleRepository.DeleteUserRoleAsync(getContent);
                return result;
            }
            return false;
        }
    }
}
