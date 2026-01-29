using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.HomePage;
using CommunityCourtOfJustice.Application.Dtos.MultimediaDto;
using CommunityCourtOfJustice.Application.Dtos.PublicationDto;
using CommunityCourtOfJustice.Application.Features.Home.Command.UpdateBanner;
using CommunityCourtOfJustice.Application.Features.Home.Query.GetAllBanners;
using CommunityCourtOfJustice.Application.Features.Multimedia.Command.AddMultimedia;
using CommunityCourtOfJustice.Application.Features.Multimedia.Command.DeleteMultimedia;
using CommunityCourtOfJustice.Application.Features.Multimedia.Command.UpdateMultimedia;
using CommunityCourtOfJustice.Application.Features.Multimedia.Query.GetAllMultimediaUnique;
using CommunityCourtOfJustice.Application.Features.Multimedia.Query.GetMultimedia;
using CommunityCourtOfJustice.Application.Features.Multimedia.Query.GetMultimediaById;
using CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetNewsAndUpdatesByType;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Application.Features.Notice_of_Registration.Query.GetAllNoticeRegistration;
using CommunityCourtOfJustice.Application.Features.PublicationModel.Command;
using CommunityCourtOfJustice.Application.Features.PublicationModel.Command.DeletePublication;
using CommunityCourtOfJustice.Application.Features.PublicationModel.Command.UpdatePublication;
using CommunityCourtOfJustice.Application.Features.PublicationModel.Query;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MultimediaController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMultimediaRepository _multimediaRepository;

        public MultimediaController(IMediator mediator, IMultimediaRepository multimediaRepository)
        {
            _mediator = mediator;
            _multimediaRepository = multimediaRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetMultimedia([FromQuery] GetMultimediaQuery query)
        {
            var content = await _mediator.Send(query);
            return Ok(content);
        }
        [HttpGet("GetMultimediaUnique")]
        public async Task<IActionResult> GetMultimediaUnique([FromQuery] GetAllMultimediaUniqueQuery query)
        {
            var content = await _mediator.Send(query);
            return Ok(content);
        }

        [HttpPost("AddMultimedia")]
        public async Task<IActionResult> AddMultimedia([FromForm] AddMultimediaDto getMultimediaDto)
        {
            var content = await _mediator.Send(new AddMultimediaCommand(getMultimediaDto));
            return Ok(content);
        }
        [HttpGet("MultimediaById")]
        public async Task<IActionResult> GetMultimediaById(int multimediaId)
        {
            var result = await _mediator.Send(new GetMultimediaByIdQuery(multimediaId));
            return Ok(result);
        }
        [HttpPut("UpdateMultimedia")]
        public async Task<IActionResult> UpdateMultimedia([FromForm] int id, [FromForm] UpdateMultimediaDto updateMultimediaDto)
        {
            var result = await _mediator.Send(new UpdateMultimediaCommand(id, updateMultimediaDto));
            return Ok(result);
        }
        [HttpDelete("DeleteMultimedia")]
        public async Task<IActionResult> DeleteMultimedia(int Id)
        {
            var result = await _mediator.Send(new DeleteMultimediaCommand(Id));
            return Ok(result);
        }

        [HttpGet("getAllByType")]
        public async Task<IActionResult> GetPublicationsByType([FromQuery] GetPublicationsByTypeQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("addPublication")]
        public async Task<IActionResult> AddPublication(PublicationDto publicationDto)
        {
            var content = await _mediator.Send(new AddPublicationCommand(publicationDto));
            return Ok(content);
        }
        [HttpPut("updatePublication")]
        public async Task<IActionResult> UpdatePublication(int Id, PublicationDto publicationDto)
        {
            var result = await _mediator.Send(new UpdatePublicationCommand(Id, publicationDto));
            return Ok(result);
        }

        [HttpDelete("deletePublication")]
        public async Task<IActionResult> DeletePublication(int Id)
        {
            var result = await _mediator.Send(new DeletePublicationCommand(Id));
            return Ok(result);
        }
        [HttpGet("getPublicationById")]
        public async Task<IActionResult> GetPublicationById(int Id)
        {
            var result = await _multimediaRepository.GetPublicationByIdAsync(Id);
            return Ok(result);
        }

        [HttpGet("getTypes")]
        public async Task<IActionResult> GetTypes()
        {
            var result = await _multimediaRepository.GetDistinctTypes();
            return Ok(result);
        }


        //[HttpGet("getAllByType")]
        //public async Task<IActionResult> GetPublicationsByType([FromQuery]string type, [FromQuery] GetPublicationsByTypeQuery query)
        //{
        //    var result = await _mediator.Send(type,query);
        //    if (result == null || !result.Any())
        //    {
        //        return BadRequest($"Publications with Type {type} Not Found!");
        //    }
        //    return Ok(result);
        //}


        [HttpGet("getAllPublication")]
        public async Task<IActionResult> GetAllPublication([FromQuery] string? searchText, [FromQuery] string? type)
        {
            var content = await _multimediaRepository.GetAllPublications(searchText,type);
            return Ok(content);
        }
    }
}