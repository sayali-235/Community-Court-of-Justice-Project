using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MenuDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Menus.Query.GetAllMenusView {
    public class GetAllViewQueryHandler : IRequestHandler<GetAllViewQuery, IEnumerable<MenuDto>> {
        private readonly IMenuRepository _menuRepository;
        private readonly IMapper _mapper;

        public GetAllViewQueryHandler(IMenuRepository menuRepository, IMapper mapper) {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MenuDto>> Handle(GetAllViewQuery request, CancellationToken cancellationToken) {
            var menuEntities = await _menuRepository.GetAllAsync();

            return _mapper.Map<List<MenuDto>>(menuEntities);
        }
    }
}
