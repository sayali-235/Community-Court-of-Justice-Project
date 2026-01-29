using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RoleMenu.Query.GetAllRoles
{
    public class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, IEnumerable<GetRoleDto>>
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _roleRepository;
        public GetAllRolesQueryHandler(IMapper mapper , IRoleRepository roleRepository)
        {
            _mapper = mapper;
            _roleRepository = roleRepository;
        }
        public async Task<IEnumerable<GetRoleDto>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
        {
            var allContent = await _roleRepository.GetAllRolesAsync(request);
            if (allContent == null)
            {
                throw new Exception("Content not found");
            }
            var contents = _mapper.Map<IEnumerable<GetRoleDto>>(allContent);
            return contents;
        } 
    }
}
