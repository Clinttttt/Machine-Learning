using MachineLearning.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MachineLearning.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetectorController : ControllerBase
    {
        private readonly MLService _mlService;
        private readonly IWebHostEnvironment _env;

        public DetectorController(MLService mlService, IWebHostEnvironment env)
        {
            _mlService = mlService;
            _env = env;
        }

        [HttpPost("check")]
        public async Task<IActionResult> CheckHandsome(IFormFile image)
        {
            if (image == null)
                return BadRequest("No image provided");

            try
            {
                // Save temp file
                var uploads = Path.Combine(_env.ContentRootPath, "uploads");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}.jpg";
                var filePath = Path.Combine(uploads, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                // Predict - pass the file path
                var (label, confidence) = _mlService.Predict(filePath);

                string message;
                bool isHandsome;

                if (confidence < 0.9f) // Threshold for "not confident"
                {
                    label = "Unknown";
                    isHandsome = false;
                    message = "Hmm, we couldn't recognize this face 🤔";
                }
                else
                {
                    isHandsome = label == "HandsomePerson";
                    message = isHandsome
                        ? "🔥 YES! You're HANDSOME! 🔥"
                        : $"Hmm, you look like {label}... 🤔";
                }

                return Ok(new
                {
                    isHandsome = isHandsome,
                    message = message,
                    confidence = confidence,
                    detectedAs = label
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
