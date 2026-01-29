
using CommunityCourtOfJustice.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityCourtOfJustice.API.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase {
        private readonly FileService _fileService;
        public FileController(FileService fileService) {
            _fileService = fileService;
        }
        [HttpPost("FileUpload")]
        public async Task<IActionResult> UploadFile(IFormFile file) {
            try {
                var fileName = await _fileService.UploadAsync(file);
                return Ok(new {
                    message = "Uploaded",
                    fileName
                });
            } catch (Exception ex) {
                return BadRequest(new {
                    error = ex.Message
                });
            }
        }
        [HttpGet("FileDownload")]
        public async Task<IActionResult> DownloadFile([FromQuery] string fileName) {
            try {
                var fileBytes = await _fileService.DownloadAsync(fileName);
                return File(fileBytes, "application/octet-stream", fileName);
            } catch (Exception ex) {
                return NotFound(new {
                    error = ex.Message
                });
            }
        }
        [HttpPut("UpdateFile")]
        public async Task<IActionResult> UpdateFile(IFormFile file, [FromQuery] string oldFileName)
        {
            try
            {
                var updatedFileName = await _fileService.UpdateAsync(file, oldFileName);
                return Ok(new
                {
                    message = "File updated successfully",
                    fileName = updatedFileName
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = ex.Message
                });
            }
        }


        [HttpDelete("DeleteFile")]
        public async Task<IActionResult> DeleteFile(string fileName)
        {
            try
            {
                var deleted = await _fileService.RemoveFileAsync(fileName);
                return Ok(new
                {
                    message = "File deleted successfully",
                    fileName
                });
            }
            catch (FileNotFoundException ex)
            {
                return NotFound(new
                {
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = $"Internal server error: {ex.Message}"
                });
            }
        }



    }
}
