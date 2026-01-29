using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MenuDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Menus.Command.UpdateMenu
{
    public class UpdateMenuCommandHandler : IRequestHandler<UpdateMenuCommand, UpdateMenuDto>
    {
        private readonly IMenuRepository _menuRepository;
        private readonly IMapper _mapper;

        public UpdateMenuCommandHandler(IMenuRepository menuRepository, IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }
        public async Task<UpdateMenuDto> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
        {
            var updatedMenu = await _menuRepository.GetMenuByMenuIdAsync(request.menuId);
            if (updatedMenu == null || updatedMenu.IsDeleted == true)
            {
                throw new Exception("menu not present");
            }
            _mapper.Map(request.updateMenuDto, updatedMenu);
            await _menuRepository.UpdateMenuAsync(updatedMenu);
            return request.updateMenuDto;

        }
    }
}
