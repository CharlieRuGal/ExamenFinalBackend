using LibraryService.WebAPI.Entities;
using LibraryService.WebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FraudController : ControllerBase
    {
        private readonly IFraudService _fraudService;

        public FraudController(IFraudService fraudService)
        {
            _fraudService = fraudService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var frauds = await _fraudService.GetAll();
            return Ok(frauds);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Fraud fraud)
        {
            if (string.IsNullOrWhiteSpace(fraud.ImpostorDetails) ||
                string.IsNullOrWhiteSpace(fraud.ContactInfo))
            {
                return BadRequest("Debe completar los datos del impostor y el contacto.");
            }

            var result = await _fraudService.Add(fraud);
            return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
        }
    }
}