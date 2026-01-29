using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AdminUser.Command.DeleteAdminUser
{
    public class DeleteAdminUserCommandHandler : IRequestHandler<DeleteAdminUserCommand, bool>
    {
        private readonly IAdminUserRepository _adminUserRepository;

        public DeleteAdminUserCommandHandler(IAdminUserRepository adminUserRepository)
        {
            _adminUserRepository = adminUserRepository;
        }

        public async Task<bool> Handle(DeleteAdminUserCommand request, CancellationToken cancellationToken)
        {
            var existingAdminUser = await _adminUserRepository.GetAdminUserByIdAsync(request.AdminUserId);

            if (existingAdminUser == null)
            {
                return false; // or throw NotFoundException
            }

            await _adminUserRepository.DeleteAdminUserAsync(request.AdminUserId);
            return true;
        }
    }
}
