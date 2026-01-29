using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AdminUserDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AdminUser.Command.CreateAdminUser
{
    public class CreateAdminUserCommandHandler : IRequestHandler<CreateAdminUserCommand, CreateAdminUserDto>
    {
        private readonly IAdminUserRepository _adminUserRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IMapper _mapper;

        public CreateAdminUserCommandHandler(IAdminUserRepository adminUserRepository, IUserRoleRepository userRoleRepository, IMapper mapper)
        {
            _adminUserRepository = adminUserRepository;
            _userRoleRepository = userRoleRepository;
            _mapper = mapper;
        }

        public async Task<CreateAdminUserDto> Handle(CreateAdminUserCommand request, CancellationToken cancellationToken)
        {
            var adminUser = _mapper.Map<CommunityCourtOfJustice.Domain.Entities.AdminUser>(request.AdminUserDto);
            var userRole = _mapper.Map<CommunityCourtOfJustice.Domain.Entities.UserRole>(request.AdminUserDto);


            adminUser.CreatedAt = DateTime.UtcNow;
            adminUser.IsDeleted = false;
            adminUser.IsActive = true;

            await _adminUserRepository.CreateAdminUserAsync(adminUser);
            userRole.AdminUserId = adminUser.AdminUserId;
            await _userRoleRepository.AddUserRoleAsync(userRole);
            return request.AdminUserDto;
        }
    }
}
