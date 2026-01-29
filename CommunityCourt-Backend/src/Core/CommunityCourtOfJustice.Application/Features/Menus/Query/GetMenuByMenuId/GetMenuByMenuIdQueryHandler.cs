using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MenuDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Menus.Query.GetMenuByMenuId
{
    public class GetMenuByMenuIdQueryHandler : IRequestHandler<GetMenuByMenuIdQuery, MenuDto>
    {
        private readonly IMenuRepository _menuRepository;
        private readonly IMapper _mapper;
        public GetMenuByMenuIdQueryHandler(IMenuRepository menuRepository, IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }
        public async Task<MenuDto> Handle(GetMenuByMenuIdQuery request, CancellationToken cancellationToken)
        {
            var getResult = await _menuRepository.GetMenuByMenuIdAsync(request.menuId);
            if (getResult == null)
            {
                throw new Exception("Menu is not present");
            }
            var result = _mapper.Map<MenuDto>(getResult);
            return result;
        }
    }
}
