using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.StructureContentDto;
using CommunityCourtOfJustice.Application.Dtos.UserRoleDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.UserRoleMenu.Query.GetAllUserRoles
{
    public class GetAllUserRoleQueryHandler : IRequestHandler<GetAllUserRoleQuery, IEnumerable<GetAllUserRoleDto>>
    {
        readonly IMapper _mapper;
        readonly IUserRoleRepository _userRepository;
        public GetAllUserRoleQueryHandler(IMapper mapper, IUserRoleRepository userRoleRepository)
        {
            _mapper = mapper;
            _userRepository = userRoleRepository;
        }
        public async Task<IEnumerable<GetAllUserRoleDto>> Handle(GetAllUserRoleQuery request, CancellationToken cancellationToken)
        { 
            var allcontent = await _userRepository.GetAllUserRolesAsync();
            if(allcontent==null)
            {
                throw new Exception("Content not found");
            }
            var contents=_mapper.Map<IEnumerable<GetAllUserRoleDto>>(allcontent);
            return contents;
        }
    }
}
