using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MenuDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Menus.Query.GetAllMenuWithSubmenu
{
    public class GetAllMenuWithSubmenuQueryHandler : IRequestHandler<GetAllMenuWithSubmenuQuery, List<MenuDto>>
    {
        private readonly IMenuRepository _menuRepository;
        private readonly IMapper _mapper;

        public GetAllMenuWithSubmenuQueryHandler(IMenuRepository menuRepository, IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }

        public async Task<List<MenuDto>> Handle(GetAllMenuWithSubmenuQuery request, CancellationToken cancellationToken)
        {
            var menuEntities = await _menuRepository.GetAllMenuSubmenuAsync(request);

            var menuDtos = _mapper.Map<List<MenuDto>>(menuEntities);

            var allmenu = await _menuRepository.GetAllAsync();

            // Set HasSubmenu manually
            foreach (var menuDto in menuDtos)
            {
                menuDto.HasSubmenu = allmenu.Any(m => m.ParentMenuId == menuDto.MenuId);
            }

            return menuDtos;
        }
    }
}
