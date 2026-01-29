using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AdminUser.Command.UpdateAdminUser
{
    public class UpdateAdminUserCommandHandler : IRequestHandler<UpdateAdminUserCommand, bool>
    {
        private readonly IAdminUserRepository _adminUserRepository;
        private readonly IMapper _mapper;

        public UpdateAdminUserCommandHandler(IAdminUserRepository adminUserRepository, IMapper mapper)
        {
            _adminUserRepository = adminUserRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(UpdateAdminUserCommand request, CancellationToken cancellationToken)
        {
            var existingAdmin = await _adminUserRepository.GetAdminUserByIdAsync(request.AdminUserDto.AdminUserId);

            if (existingAdmin == null)
            {
                return false; 
            }

            _mapper.Map(request.AdminUserDto, existingAdmin); 

            await _adminUserRepository.UpdateAdminUserAsync(existingAdmin);

            return true;
        }
    }
}
