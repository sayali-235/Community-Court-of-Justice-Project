using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.FooterDtos;
using CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Command.AddContactInfo;
using CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Command.DeleteContactInfo;
using CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Command.UpdateContactInfo;
using CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Query.GetAllContactInfo;
using CommunityCourtOfJustice.Application.Features.Footer.ContactInfos.Query.GetContactInfoById;
using CommunityCourtOfJustice.Application.Features.Footer.Legals.Command.AddLegal;
using CommunityCourtOfJustice.Application.Features.Footer.Legals.Command.DeleteLegal;
using CommunityCourtOfJustice.Application.Features.Footer.Legals.Command.UpdateLegal;
using CommunityCourtOfJustice.Application.Features.Footer.Legals.Query.GetAllLegal;
using CommunityCourtOfJustice.Application.Features.Footer.Legals.Query.GetLegalById;
using CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Command.AddQuickLink;
using CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Command.DeleteQuickLink;
using CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Command.UpdateQuickLink;
using CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Query.GetAllQuickLinks;
using CommunityCourtOfJustice.Application.Features.Footer.QuickLinkss.Query.GetQuickLinkById;
using CommunityCourtOfJustice.Application.Features.Footer.Tenders.Command.AddTender;
using CommunityCourtOfJustice.Application.Features.Footer.Tenders.Command.DeleteTender;
using CommunityCourtOfJustice.Application.Features.Footer.Tenders.Command.UpdateTender;
using CommunityCourtOfJustice.Application.Features.Footer.Tenders.Query.GetAllTenders;
using CommunityCourtOfJustice.Application.Features.Footer.Tenders.Query.GetTenderById;
using CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Command.AddVacancy;
using CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Command.DeleteVacancy;
using CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Command.UpdateVacancy;
using CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Query.GetAllVacancy;
using CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Query.GetVacancyById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FooterController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IFooterRepository _footerRepository;

        public FooterController(IMediator mediator, IFooterRepository footerRepository)
        {
            _mediator = mediator;
            _footerRepository = footerRepository;
        }

        //Contact Info
        [HttpGet("GetAllContactInfo")]
        public async Task<IActionResult> GetAllContactInfo([FromQuery] GetAllContactInfoQuery request)
        {
            //var result = await _mediator.Send(new GetAllContactInfoQuery());
            var result = await _mediator.Send(request);
            return Ok(result);
        }
        [HttpGet("GetContactInfoById")]
        public async Task<IActionResult> GetContactInfoById(int contactInfoId)
        {
            var result = await _mediator.Send(new GetContactInfoByIdQuery(contactInfoId));
            return Ok(result);
        }


        [HttpPost("AddContactInfo")]
        public async Task<IActionResult> AddContactInfo(AddContactInfoDto addContactInfoDto)
        {
            var result = await _mediator.Send(new AddContactInfoCommand(addContactInfoDto));
            return Ok(result);
        }

        [HttpPut("UpdateContactInfo")]
        public async Task<IActionResult> UpdateContactInfo(int ContactInfoId, [FromForm] UpdateContactInfoDto updateContactInfoDto)
        {
            var result = await _mediator.Send(new UpdateContactInfoCommand(ContactInfoId, updateContactInfoDto));
            return Ok(result);
        }

        [HttpDelete("DeleteContactInfo")]
        public async Task<IActionResult> DeleteContactInfo(int ContactInfoId)
        {
            var result = await _mediator.Send(new DeleteContactInfoCommand(ContactInfoId));
            return Ok(result);
        }

        //Vacancy
        [HttpGet("GetAllVacancy")]
        public async Task<IActionResult> GetAllVacancies([FromQuery] GetAllVacancyQuery request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpGet("GetVacancyById")]
        public async Task<IActionResult> GetVacancyById(int vacancyId)
        {
            var result = await _mediator.Send(new GetVacancyByIdQuery(vacancyId));
            return Ok(result);
        }

        [HttpPost("AddVacancy")]
        public async Task<IActionResult> AddVacancy([FromForm] VacancyDto vacancyDto)
        {
            var result = await _mediator.Send(new AddVacancyCommand(vacancyDto));
            return Ok(result);
        }

        [HttpPut("UpdateVacancy")]
        public async Task<IActionResult> UpdateVacancy(int vacancyId, [FromForm] UpdateVacancyDto updateVacancyDto)
        {
            var result = await _mediator.Send(new UpdateVacancyCommand(vacancyId, updateVacancyDto));
            return Ok(result);
        }

        [HttpDelete("DeleteVacancy")]
        public async Task<IActionResult> DeleteVacancy(int vacancyId)
        {
            var result = await _mediator.Send(new DeleteVacancyCommand(vacancyId));
            return Ok(result);
        }


        //QuickLink
        [HttpGet("getAllQuickLinks")]
        public async Task<IActionResult> GetAllQuickLinks([FromQuery] GetAllQuickLinksQuery request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPost("addQuickLink")]
        public async Task<IActionResult> AddQuickLink(AddQuickLinkDto addQuickLinkDto)
        {
            var result = await _mediator.Send(new AddQuickLinkCommand(addQuickLinkDto));
            return Ok(result);
        }

        [HttpPut("updateQuickLink")]
        public async Task<IActionResult> UpdateQuickLink(int quickLinkId, [FromForm] UpdateQuickLinkDto updateQuickLinkDto)
        {
            var result = await _mediator.Send(new UpdateQuickLinkCommand(quickLinkId, updateQuickLinkDto));
            return Ok(result);
        }

        [HttpDelete("deleteQuickLink")]
        public async Task<IActionResult> DeleteQuickLink(int quickLinkId)
        {
            var result = await _mediator.Send(new DeleteQuickLinkCommand(quickLinkId));
            return Ok(result);
        }


        [HttpGet("GetQuickLinkById")]
        public async Task<IActionResult> GetQuickLinkById(int quickLinkId)
        {
            var result = await _mediator.Send(new GetQuickLinkByIdQuery(quickLinkId));
            return Ok(result);
        }
        //Tenders
        [HttpGet("GetAllTenders")]
        public async Task<IActionResult> GetAllTenders([FromQuery] GetAllTendersQuery request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpGet("GetTenderById")]
        public async Task<IActionResult> GetTenderById(int tenderId)
        {
            var result = await _mediator.Send(new GetTenderByIdQuery(tenderId));
            return Ok(result);
        }

        [HttpPost("AddTender")]
        public async Task<IActionResult> AddTender([FromForm] TendersDto tendersDto)
        {
            var result = await _mediator.Send(new AddTenderCommand(tendersDto));
            return Ok(result);
        }

        [HttpPut("UpdateTender")]
        public async Task<IActionResult> UpdateTender(int tenderId, [FromForm] UpdateTendersDto updateTendersDto)
        {
            var result = await _mediator.Send(new UpdateTenderCommand(tenderId, updateTendersDto));
            return Ok(result);
        }

        [HttpDelete("DeleteTender")]
        public async Task<IActionResult> DeleteTender(int tenderId)
        {
            var result = await _mediator.Send(new DeleteTenderCommand(tenderId));
            return Ok(result);
        }

        //legal
        [HttpGet("GetAllLegal")]
        public async Task<IActionResult> GetAllLegals([FromQuery] GetAllLegalQuery request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpGet("GetLegalById")]
        public async Task<IActionResult> GetLegalById(int legalId)
        {
            var result = await _mediator.Send(new GetLegalByIdQuery(legalId));
            return Ok(result);
        }

        [HttpPost("AddLegal")]
        public async Task<IActionResult> AddLegal(LegalDto legalDto)
        {
            var result = await _mediator.Send(new AddLegalCommand(legalDto));
            return Ok(result);
        }

        [HttpPut("UpdateLegal")]
        public async Task<IActionResult> UpdateLegal(int legalId, [FromForm] UpdateLegalDto updateLegalDto)
        {
            var result = await _mediator.Send(new UpdateLegalCommand(legalId, updateLegalDto));
            return Ok(result);
        }

        [HttpDelete("DeleteLegal")]
        public async Task<IActionResult> DeleteLegal(int legalId)
        {
            var result = await _mediator.Send(new DeleteLegalCommand(legalId));
            return Ok(result);
        }

    }
}
