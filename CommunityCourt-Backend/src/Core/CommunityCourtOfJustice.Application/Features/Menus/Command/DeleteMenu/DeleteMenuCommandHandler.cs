using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Menus.Command.DeleteMenu
{
    public class DeleteMenuCommandHandler : IRequestHandler<DeleteMenuCommand, bool>
    {
        readonly IMenuRepository _menuRepository;
        readonly IMapper _mapper;

        public DeleteMenuCommandHandler(IMenuRepository menuRepository, IMapper mapper)
        {
            _menuRepository = menuRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
        {
            var deleteResult = await _menuRepository.GetMenuByMenuIdAsync(request.menuId);
            if (deleteResult == null)
            {
                throw new Exception("Menu is Not Present");
            }
            var result = await _menuRepository.DeleteMenuByMenuIdAsync(deleteResult);
            return result;
        }
    }
}
