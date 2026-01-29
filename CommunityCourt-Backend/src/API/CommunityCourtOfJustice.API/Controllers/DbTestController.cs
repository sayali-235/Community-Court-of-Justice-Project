using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DbTestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DbTestController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("check-connection")]
        public IActionResult CheckDatabaseConnection()
        {
            try
            {
                var canConnect = _context.Database.CanConnect();
                return Ok(new { success = canConnect });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}
