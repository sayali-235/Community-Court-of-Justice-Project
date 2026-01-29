using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AdminUserDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AdminUser.Query.GetAdminUserById
{
    public class GetAdminUserByIdQueryHandler : IRequestHandler<GetAdminUserByIdQuery, GetAdminUserByIdDto>
    {
        private readonly IAdminUserRepository _adminUserRepository;
        private readonly IMapper _mapper;

        public GetAdminUserByIdQueryHandler(IAdminUserRepository adminUserRepository, IMapper mapper)
        {
            _adminUserRepository = adminUserRepository;
            _mapper = mapper;
        }

        public async Task<GetAdminUserByIdDto> Handle(GetAdminUserByIdQuery request, CancellationToken cancellationToken)
        {
            var adminUser = await _adminUserRepository.GetAdminUserByIdAsync(request.Id);
            if (adminUser == null)
            {
                // You can throw a NotFoundException or return null depending on how you handle errors
                return null!;
            }

            return _mapper.Map<GetAdminUserByIdDto>(adminUser);
        }
    }
}
