using CommunityCourtOfJustice.Application.Dtos.MenuDto;
using CommunityCourtOfJustice.Application.Features.Menus.Command.AddMenus;
using CommunityCourtOfJustice.Application.Features.Menus.Command.DeleteMenu;
using CommunityCourtOfJustice.Application.Features.Menus.Command.UpdateMenu;
using CommunityCourtOfJustice.Application.Features.Menus.Query;
using CommunityCourtOfJustice.Application.Features.Menus.Query.GetAllMenusView;
using CommunityCourtOfJustice.Application.Features.Menus.Query.GetAllMenuWithSubmenu;
using CommunityCourtOfJustice.Application.Features.Menus.Query.GetMenuByMenuId;
using CommunityCourtOfJustice.Application.Features.Menus.Query.GetMenuWithChildren;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MenuController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllMenuSubMenu")]
        public async Task<IActionResult> GetAllMenuSubMenuAsync([FromQuery]GetAllMenuWithSubmenuQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);

        }
        [HttpGet("GetAllMenusView")]
        public async Task<IActionResult> GetAllMenusview()
        {
            var result = await _mediator.Send(new GetAllViewQuery());
            return Ok(result);
        }
        [HttpGet("GetMenuByMenuId")]
        public async Task<IActionResult> GetMenuByMenuId(int menuId)
        {
            var result = await _mediator.Send(new GetMenuByMenuIdQuery(menuId));
            return Ok(result);
        }

        [HttpGet("getAllMenus")]
        public async Task<IActionResult> GetAllMenus([FromQuery]GetAllMenusQuery query)
        {
            //int languageId;
            //if (lan == null)
            //{
            //    languageId = 1;
            //}
            //else
            //{
            //    languageId = int.Parse(lan);
            //}
            var result = await _mediator.Send(query);
            //if (result == null || !result.Any())
            //{
            //    return NotFound("No menus found.");
            //}
            return Ok(result);
        }

        [HttpGet("getSubMenuByMenuId/{id}")]
        public async Task<IActionResult> GetMenuById(int id)
        {
            var result = await _mediator.Send(new GetSubMenusByParentIdQuery(id));
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddMenu(AddMenuDto addMenuDto)
        {
            var result = await _mediator.Send(new AddMenusCommand(addMenuDto));
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateMenu(int menuId,UpdateMenuDto updateMenuDto)
        {
            var result = await _mediator.Send(new UpdateMenuCommand(menuId, updateMenuDto));
            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteMenu(int menuId)
        {
            var result = await _mediator.Send(new DeleteMenuCommand(menuId));
            return Ok(result);
        }
    }
}
