using CommunityCourtOfJustice.Application.Dtos.Case;
using CommunityCourtOfJustice.Application.Features.Case.Command.CreateCase;
using CommunityCourtOfJustice.Application.Features.Case.Command.DeleteCase;
using CommunityCourtOfJustice.Application.Features.Case.Command.UpdateCase;
using CommunityCourtOfJustice.Application.Features.Case.Query.GetAllCases;
using CommunityCourtOfJustice.Application.Features.Case.Query.GetCaseById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CaseController : ControllerBase
    {
        private readonly IMediator _mediator;

        // Constructor to inject MediatR
        public CaseController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("getAllCases")]
        public async Task<ActionResult<IEnumerable<CaseWithIdDto>>> GetAllCases([FromQuery] GetAllCasesQuery query)
        {
            try
            {
                var cases = await _mediator.Send(query);
                return Ok(cases);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        //[HttpGet("GetAllArchievedCases")]
        //public async Task<IActionResult> GetAllArchievedCases()
        //{
        //    var sections = await _mediator.Send(new GetAllArchievedCasesQuery());
        //    return Ok(sections);
        //}



        // GET api/case/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CaseWithIdDto>> GetCaseById(int id)
        {
            try
            {
                var caseDto = await _mediator.Send(new GetCaseByIdQuery(id));
                return Ok(caseDto);
            }
            catch (Exception ex)
            {
                return NotFound($"Case with Id {id} not found. {ex.Message}");
            }
        }





        [HttpPost]
        public async Task<ActionResult<CaseDto>> CreateCase([FromForm] CaseDto caseDto)
        {
            try
            {
                var createdCase = await _mediator.Send(new CreateCaseCommand(caseDto));
                return Ok(createdCase);
            }
            catch (Exception ex)
            {
                return BadRequest($"Failed to create case: {ex.InnerException?.Message ?? ex.Message}");
            }
        }







        [HttpPut("cases/{id}")]
        public async Task<IActionResult> UpdateCase( int Id,[FromForm] CaseDto caseDto)
        {
            var result = await _mediator.Send(new UpdateCaseCommand(Id,caseDto));

            return Ok(result);
        }


        [HttpDelete]
        public async Task<IActionResult> DeleteCase([FromQuery] int id)
        {
            var command = new DeleteCaseCommand(id);
            var result = await _mediator.Send(command);

            if (result == null)
            {
                return NotFound($"Case with ID {id} not found or failed to delete.");
            }


            return Ok(result);
        }

    }
}
