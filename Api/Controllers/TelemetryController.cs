using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SupplyForge.App.Services;
using SupplyForge.App.Interfaces;
namespace SupplyForge.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TelemetryController : ControllerBase
    {
        private readonly ITelemetryService _telemetryService;

        public TelemetryController(ITelemetryService telemetryService)
        {
            _telemetryService = telemetryService;
        }

        [HttpGet("last-location/{deviceId}")]
        public async Task<IActionResult> GetLastLocation(Guid deviceId)
        {
            if (deviceId == Guid.Empty)
            {
                return BadRequest("Device ID cannot be empty.");
            }
            try
            {
                var location = await _telemetryService.GetLastlocation(deviceId);
                return Ok(location);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if you have a logging mechanism
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
    }
}
