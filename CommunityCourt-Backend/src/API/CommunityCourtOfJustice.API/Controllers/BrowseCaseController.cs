using CommunityCourtOfJustice.Application.Dtos.BrowseCaseDto;
using CommunityCourtOfJustice.Application.Features.BrowseCase.Command.CreateBrowseCase;
using CommunityCourtOfJustice.Application.Features.BrowseCase.Command.DeleteBrowseCase;
using CommunityCourtOfJustice.Application.Features.BrowseCase.Command.UpdateBrowseCase;
using CommunityCourtOfJustice.Application.Features.BrowseCase.Query.GetAllBrowseCases;
using CommunityCourtOfJustice.Application.Features.BrowseCase.Query.GetBrowseCasesByFilter;
using CommunityCourtOfJustice.Application.Features.BrowseCase.Query.GetBrowseCasesById;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrowseCaseController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BrowseCaseController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //[HttpGet]
        //public async Task<ActionResult<List<BrowseCaseDto>>> GetAll()
        //{
        //    var result = await _mediator.Send(new GetAllBrowseCasesQuery());
        //    return Ok(result);
        //}

        [HttpGet("getAllBrowseCases")]
        public async Task<ActionResult<List<BrowseCaseDto>>> GetAll([FromQuery] GetAllBrowseCasesQuery query)
        {
            try
            {
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBrowseCaseById(int id)
        {
            var result = await _mediator.Send(new GetBrowseCasesByIdQuery(id));

            if (result == null)
                return NotFound($"Browse case with ID {id} not found.");

            return Ok(result);
        }

        // POST: api/BrowseCase
        [HttpPost]
        public async Task<IActionResult> CreateBrowseCase([FromBody] CreateBrowseCaseCommand command)
        {
            // Send the command to the mediator
            var result = await _mediator.Send(command);

            // Return a Created response with the newly created BrowseCaseDto
            return CreatedAtAction(nameof(GetBrowseCaseById), new { id = result.Id }, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateBrowseCase([FromBody] UpdateBrowseCaseCommand command)
            {
            // Send the command to the mediator
            var result = await _mediator.Send(command);

            // Return a 200 OK response with the updated BrowseCaseDto
            return Ok(result);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteBrowseCase([FromQuery] int id)
        {
            var result = await _mediator.Send(new DeleteBrowseCaseCommand(id));
            if (!result)
                return NotFound();
            return Ok(new { message = "Deleted sucessfully" });
        }


        [HttpPost("filter")]
        public async Task<IActionResult> GetBrowseCasesByFilter([FromBody] BrowseCaseFilterDto filterDto)
        {
            var query = new GetBrowseCasesByFilterQuery(filterDto);
            var result = await _mediator.Send(query);

            if (result == null || result.Count == 0)
            {
                return Ok(new
                {
                    message = "No cases available for the specified search criteria.",
                    data = new List<BrowseCaseDto>()
                });
            }

            return Ok(new
            {
                message = "Cases retrieved successfully.",
                data = result
            });
        }

    }
}
