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

namespace CommunityCourtOfJustice.Application.Features.UserRoleMenu.Query.GetUserRoleById
{
    public class GetUserRoleByIdQueryHandler : IRequestHandler<GetUserRoleByIdQuery, GetAllUserRoleDto>
    {
        private readonly IMapper _mapper;
        private readonly IUserRoleRepository _userRoleRepository;
        public GetUserRoleByIdQueryHandler(IUserRoleRepository userRoleRepository, IMapper mapper)
        {
            _mapper = mapper;
            _userRoleRepository = userRoleRepository;
        } 
        public async Task<GetAllUserRoleDto> Handle(GetUserRoleByIdQuery request, CancellationToken cancellationToken)
        { 
            var content = await _userRoleRepository.GetUserRoleByIdAsync(request.userRoleId);
            if (content == null)
            {
                throw new Exception("Content Not Found");
            }
            var getContents=_mapper.Map<GetAllUserRoleDto>(content);
            return getContents;
        }
    }
}
