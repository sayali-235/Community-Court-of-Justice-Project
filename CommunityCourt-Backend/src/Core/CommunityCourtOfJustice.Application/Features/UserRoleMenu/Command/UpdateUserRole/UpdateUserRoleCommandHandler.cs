using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.UserRoleDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.UserRoleMenu.Command.UpdateUserRole
{
    public class UpdateUserRoleCommandHandler : IRequestHandler<UpdateUserRoleCommand, UpdateUserRoleDto>
    {
        private readonly IMapper _mapper;
        private readonly IUserRoleRepository _userRoleRepository;
        public UpdateUserRoleCommandHandler(IMapper mapper, IUserRoleRepository userRoleRepository)
        {
            _mapper = mapper;
            _userRoleRepository = userRoleRepository;
        }
        public async Task<UpdateUserRoleDto> Handle(UpdateUserRoleCommand request, CancellationToken cancellationToken)
        { 
            var updatedContent = await _userRoleRepository.GetUserRoleByUserRoleIdAsync(request.userRoleId);
            if (updatedContent == null || updatedContent.IsDeleted == true)
            {
                throw new Exception("content not found");
            }
            _mapper.Map(request.updateUserRoleDto, updatedContent);
            var result = await _userRoleRepository.UpdateUserRoleAsync(updatedContent);
            return request.updateUserRoleDto;
        }
    }
}
