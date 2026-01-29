using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AdminUserDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AdminUser.Query.GetAllAdminusers
{
    public class GetAllAdminusersQueryHandler : IRequestHandler<GetAllAdminusersQuery, List<GetAllAdminUserDto>>
    {
        private readonly IAdminUserRepository _adminUserRepository;
        private readonly IMapper _mapper;

        public GetAllAdminusersQueryHandler(IAdminUserRepository adminUserRepository, IMapper mapper)
        {
            _adminUserRepository = adminUserRepository;
            _mapper = mapper;
        }

        public async Task<List<GetAllAdminUserDto>> Handle(GetAllAdminusersQuery request, CancellationToken cancellationToken)
        {
            var adminUsers = await _adminUserRepository.GetAllAdminUsersAsync();
            return _mapper.Map<List<GetAllAdminUserDto>>(adminUsers);
        }
    }
}
