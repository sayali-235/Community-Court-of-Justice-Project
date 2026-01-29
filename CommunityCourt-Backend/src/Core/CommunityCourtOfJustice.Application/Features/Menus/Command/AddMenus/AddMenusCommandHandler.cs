using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.MenuDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Menus.Command.AddMenus
{
    public class AddMenusCommandHandler : IRequestHandler<AddMenusCommand, AddMenuDto>
    {
        readonly IMenuRepository _menuRepository;
        readonly IMapper _mapper;

        public AddMenusCommandHandler(IMenuRepository menuRepository, IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }
        public async Task<AddMenuDto> Handle(AddMenusCommand request, CancellationToken cancellationToken)
        {
            var result = new Menu();
            _mapper.Map(request.addMenuDto, result);
            await _menuRepository.AddMenuAsync(result);
            return request.addMenuDto;
        }
    }
}
