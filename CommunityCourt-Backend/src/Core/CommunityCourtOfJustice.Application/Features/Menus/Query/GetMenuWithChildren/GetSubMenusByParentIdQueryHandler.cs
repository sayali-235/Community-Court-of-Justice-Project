using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MenuDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Menus.Query.GetMenuWithChildren
{
    public class GetSubMenusByParentIdQueryHandler : IRequestHandler<GetSubMenusByParentIdQuery, List<MenuDto>>
    {
        private readonly IMenuRepository _menuRepository;
        private readonly IMapper _mapper;

        public GetSubMenusByParentIdQueryHandler(IMenuRepository menuRepository, IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }

        public async Task<List<MenuDto>> Handle(GetSubMenusByParentIdQuery request, CancellationToken cancellationToken)
        {
            var subMenus = await _menuRepository.GetSubMenusAsync(request.ParentMenuId);
            return _mapper.Map<List<MenuDto>>(subMenus);
        }
    }
}
