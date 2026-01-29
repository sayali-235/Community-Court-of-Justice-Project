using CommunityCourtOfJustice.API.Services;
using CommunityCourtOfJustice.Application.Contracts.Infrastructure;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using CommunityCourtOfJustice.Application.Dtos.NewsLetterDto;
using CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Command.CreateNewsAndUpdates;
using CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Command.DeleteNewsAndUpdates;
using CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Command.UpdateNewsAndUpdates;
using CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetAllNewsAndUpdates;
using CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetcurrenthistoryMaintenanceAlert;
using CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetLatestNewsById;
using CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Query.GetNewsAndUpdatesByType;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityCourtOfJustice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsAndUpdatesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IEmailService _emailService;
        private readonly INewsLetterSubscriptonRepository _newsLetterSubscriptonRepository;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly FileService _fileService;



        public NewsAndUpdatesController(IMediator mediator, IEmailService emailService, INewsLetterSubscriptonRepository newsLetterSubscriptonRepository, IServiceScopeFactory serviceScopeFactory, FileService fileService)
        {
            _mediator = mediator;
            _emailService = emailService;
            _newsLetterSubscriptonRepository = newsLetterSubscriptonRepository;
            _serviceScopeFactory = serviceScopeFactory;
            _fileService = fileService;
        }

        //[HttpGet]
        //public async Task<IActionResult> GetAllNewsAndUpdates()
        //{
        //    var newsItems = await _mediator.Send(new GetAllNewsAndUpdatesQuery());
        //    return Ok(newsItems);
        //}

        [HttpGet("getAllNewsAndUpdates")]
        public async Task<ActionResult<IEnumerable<NewsAndUpdatesDto>>> GetAllNewsAndUpdates([FromQuery] GetAllNewsAndUpdatesQuery query)
        {
            try
            {   
                var newsItems = await _mediator.Send(query);
                return Ok(newsItems);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpGet("type/{type}")]
        public async Task<IActionResult> GetNewsByType(string type)
        {
            var result = await _mediator.Send(new GetNewsAndUpdatesByTypeQuery(type));
            if (result == null || !result.Any())
            {
                return BadRequest($"News with Type {type} Not Found!");
            }
            return Ok(result);
        }

        // Endpoint for Current Maintenance Alerts
        [HttpGet("maintenancealert/current")]
        public async Task<IActionResult> GetCurrentMaintenanceAlerts()
        {
            var result = await _mediator.Send(new GetCurrentAndHistoryMaintenanceAlertQuery());

            // Filter and return only current maintenance alerts
            var currentAlerts = result.CurrentAlerts;

            if (currentAlerts == null || !currentAlerts.Any())
            {
                return NotFound("No current maintenance alerts found.");
            }

            return Ok(currentAlerts);
        }

        // Endpoint for History Maintenance Alerts
        [HttpGet("maintenancealert/history")]
        public async Task<IActionResult> GetHistoryMaintenanceAlerts()
        {
            var result = await _mediator.Send(new GetCurrentAndHistoryMaintenanceAlertQuery());

            // Filter and return only history maintenance alerts
            var historyAlerts = result.HistoryAlerts;

            if (historyAlerts == null || !historyAlerts.Any())
            {
                return NotFound("No history maintenance alerts found.");
            }

            return Ok(historyAlerts);
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetLatestNewsById(int id)
        {
            var newsItem = await _mediator.Send(new GetLatestNewsByIdQuery(id));
            if (newsItem == null) {
                return NotFound($"Item with ID {id} Not Found");
            }
            return Ok(newsItem);
        }

        


        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateNewsAndUpdatesDto newsDto)
        {
            if (newsDto == null)
            {
                return BadRequest("News data is required.");
            }

            // Handle file upload if present
            if (newsDto.File != null && newsDto.File.Length > 0)
            {
                try
                {
                    var fileName = await _fileService.UploadAsync(newsDto.File); // Inject FileService
                    newsDto.FilePath = fileName;
                    newsDto.FileType = newsDto.File.ContentType.Split('/')[0]; // e.g., "image", "video"
                }
                catch (Exception ex)
                {
                    return BadRequest($"File upload failed: {ex.Message}");
                }
            }

            var command = new CreateNewsAndUpdatesCommand(newsDto);
            var newId = await _mediator.Send(command);

            var subscribers = await _newsLetterSubscriptonRepository.GetAllSubscriptionEmailsAsync();

            var placeholders = new Dictionary<string, string> {
        { "newsTitle", newsDto.Title },
        { "newsContent", newsDto.Content }
    };

            Task.Run(async () =>
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var scopedEmailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                foreach (var subscriber in subscribers)
                {
                    var personalizedPlaceholders = new Dictionary<string, string>(placeholders)
            {
                { "NAME", subscriber.Name },
                { "EMAIL", subscriber.Email }
            };

                    try
                    {
                        await scopedEmailService.SendTemplatedEmailAsync(
                            subscriber.Email,
                            "newsdata",
                            personalizedPlaceholders
                        );
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error sending email to {subscriber.Email}: {ex.Message}");
                    }
                }
            });

            return CreatedAtAction(nameof(GetLatestNewsById), new { id = newId }, new
            {
                message = $"News item with ID {newId} created successfully",
                id = newId
            });
        }



        


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] NewsAndUpdatesDto newsDto)
        {
            if (newsDto == null)
            {
                return BadRequest("News data is required.");
            }

            if (id != newsDto.Id)
            {
                return BadRequest("ID in URL does not match ID in the body.");
            }

            // Handle new file upload (optional)
            if (newsDto.File != null && newsDto.File.Length > 0)
            {
                try
                {
                    var fileName = await _fileService.UploadAsync(newsDto.File);
                    newsDto.FilePath = fileName;
                    newsDto.FileType = newsDto.File.ContentType.Split('/')[0];
                }
                catch (Exception ex)
                {
                    return BadRequest($"File upload failed: {ex.Message}");
                }
            }

            var command = new UpdateNewsAndUpdatesCommand(newsDto);
            var updatedId = await _mediator.Send(command);

            return Ok(new { message = $"News item with ID {updatedId} updated successfully." });
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int id)
        {
            var command = new DeleteNewsAndUpdateCommand(id);
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(new { message = $"News item with ID {id} not found or already deleted." });
            }

            return Ok(new { message = $"News item with ID {id} has been deleted successfully." });
        }


    }
}
