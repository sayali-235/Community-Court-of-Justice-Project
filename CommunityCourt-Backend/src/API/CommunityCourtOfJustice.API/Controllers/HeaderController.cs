using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto.FAQDto;
using CommunityCourtOfJustice.Application.Features.Header.Command.AddHeader;
using CommunityCourtOfJustice.Application.Features.Header.Command.DeleteAboutUsContent;
using CommunityCourtOfJustice.Application.Features.Header.Command.UpdateHeader;
using CommunityCourtOfJustice.Application.Features.Header.FAQs.Command.AddFAQ;
using CommunityCourtOfJustice.Application.Features.Header.FAQs.Command.DeleteFAQ;
using CommunityCourtOfJustice.Application.Features.Header.FAQs.Command.UpdateFAQ;
using CommunityCourtOfJustice.Application.Features.Header.FAQs.Query.GetAllFAQ;
using CommunityCourtOfJustice.Application.Features.Header.FAQs.Query.GetFAQById;
using CommunityCourtOfJustice.Application.Features.Header.Query.GetHeader;
using CommunityCourtOfJustice.Application.Features.Header.Query.GetHeaderById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class HeaderController : ControllerBase {
        private readonly IMediator _mediator;
        public HeaderController(IMediator mediator) {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHeader([FromQuery] GetAllHeaderQuery request) {
            //var content = await _mediator.Send(new GetAllHeaderQuery());
            var content = await _mediator.Send(request);
            return Ok(content);
        }
        [HttpGet("{HeaderId}")]
        public async Task<IActionResult> GetHeaderById(int HeaderId) {
            var result = await _mediator.Send(new GetHeaderByIdQuery(HeaderId));
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> AddHeader(AddHeaderDto addHeaderDto) {
            var result = await _mediator.Send(new AddHeaderCommand(addHeaderDto));
            return Ok(result);
        }
        [HttpPut("{HeaderId}")]
        public async Task<IActionResult> UpdateHeader(int HeaderId, UpdateHeaderDto updateHeaderDto) {
            var result = await _mediator.Send(new UpdateHeaderCommand(HeaderId, updateHeaderDto));
            return Ok(result);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteHeader([FromQuery] int courtInfoId) {
            var result = await _mediator.Send(new DeleteHeaderCommand(courtInfoId));
            return Ok(result);
        }

        //FAQ
        [HttpGet("FAQ")]
        public async Task<IActionResult> GetAllFAQ([FromQuery] GetAllFAQQuery query) {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("FAQById")]
        public async Task<IActionResult> GetFAQById(int faqId) {
            var result = await _mediator.Send(new GetFAQByIdQuery(faqId));
            return Ok(result);
        }
        [HttpPost("AddFAQ")]
        public async Task<IActionResult> AddFAQ(AddFAQDto addFaqDto) {
            var result = await _mediator.Send(new AddFAQCommand(addFaqDto));
            return Ok(result);
        }
        [HttpPut("UpdateFAQ")]
        public async Task<IActionResult> UpdateFAQ(int faqId, UpdateFaqDto updateFaqDto) {
            var result = await _mediator.Send(new UpdateFAQCommand(faqId, updateFaqDto));
            return Ok(result);
        }
        [HttpDelete("DeleteFAQ")]
        public async Task<IActionResult> DeleteFAQ(int faqId) {
            var result = await _mediator.Send(new DeleteFAQCommand(faqId));
            return Ok(result);
        }
    }
}
