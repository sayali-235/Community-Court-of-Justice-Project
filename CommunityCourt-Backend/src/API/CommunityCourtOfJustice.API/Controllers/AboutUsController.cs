using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Features.AboutUs.Command.AddAboutUsContent;
using CommunityCourtOfJustice.Application.Features.AboutUs.Command.DeleteAboutUsContent;
using CommunityCourtOfJustice.Application.Features.AboutUs.Command.UpdateAboutUsContent;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContent;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentById;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentByMenuId;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAboutUsContentBySectionId;
using CommunityCourtOfJustice.Application.Features.AboutUs.Query.GetAllAboutUsSections;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutUsController : ControllerBase {
        private readonly IMediator _mediator;
        private readonly IAboutUsRepository _aboutUsRepository;
        public AboutUsController(IMediator mediator, IAboutUsRepository aboutUsRepository) {
            _mediator = mediator;
            _aboutUsRepository = aboutUsRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAboutUsContent() {


            //int languageId;
            //if (lan == null) {
            //    languageId = 1;
            //} else {
            //    languageId = int.Parse(lan);
            //}
            var content = await _mediator.Send(new GetAllAbousUsContentQuery());
            return Ok(content);
        }

        [HttpGet("aboutUsSection")]
        public async Task<IActionResult> GetAllAboutUsSections() {
            var sections = await _mediator.Send(new GetAllAboutUsSectionsQuery());
            return Ok(sections);
        }

        [HttpGet("{aboutUsContentId}")]
        public async Task<IActionResult> GetAboutUsContentById(int aboutUsContentId) {
            var result = await _mediator.Send(new GetAboutUsContentByIdQuery(aboutUsContentId));
            return Ok(result);
        }
        [HttpGet("ContentByMenuId")]
        public async Task<IActionResult> GetContentByMenuId([FromQuery] GetAboutUsContentByMenuIdQuery query)
        {
            var result =await _mediator.Send(query);
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> AddAboutUsContent(AddAboutUsContentDto addAboutUsContentDto) {
            var result = await _mediator.Send(new AddAboutUsContentCommand(addAboutUsContentDto));
            return Ok(result);
        }
        [HttpPut("{aboutUsContentId}")]
        public async Task<IActionResult> UpdateAboutUsContent(int aboutUsContentId, UpdateAboutUsContentDto updateAboutUsContentDto) {
            var result = await _mediator.Send(new UpdateAboutUsContentCommand(aboutUsContentId, updateAboutUsContentDto));
            return Ok(result);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteAboutUsContentById(int aboutUsContentId) {
            var result = await _mediator.Send(new DeleteAboutUsContentCommand(aboutUsContentId));
            return Ok(result);
        }

        //bysectionid
        [HttpGet("GetBySectionId")]
        public async Task<IActionResult> GetAboutUsContentBySectionId([FromQuery]GetAboutUsContentBySectionIdQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("GetBysectionIdAndLanguageId")]
        public async Task<IActionResult> GetContentBySectionIdAndLanguageId([FromQuery] int sectionId, [FromQuery]int languageId)
        {
            var result = await _aboutUsRepository.GetContentBySectionIdAndLanguageId(sectionId, languageId);
            return Ok(result);
        }

        [HttpGet("GetContentByMenuIdAndLanguageId")]
        public async Task<IActionResult> GetContentByMenuIdAndLanguageId([FromQuery] int menuId, [FromQuery] int languageId)
        {
            var result = await _aboutUsRepository.GetContentByMenuIdandLanguageIdAsync(menuId, languageId);
            return Ok(result);
        }
    }
}
