using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GreenBowlFoods.Application.Services;
using System.Threading.Tasks;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TraceabilityController : ControllerBase
    {
        private readonly TraceabilityService _traceabilityService;

        public TraceabilityController(TraceabilityService traceabilityService)
        {
            _traceabilityService = traceabilityService;
        }

        [HttpGet("forward/{lotNumber}")]
        public async Task<IActionResult> TraceForward(string lotNumber)
        {
            var result = await _traceabilityService.TraceForwardAsync(lotNumber);
            return Ok(result);
        }

        [HttpGet("backward/{lotNumber}")]
        public async Task<IActionResult> TraceBackward(string lotNumber)
        {
            var result = await _traceabilityService.TraceBackwardAsync(lotNumber);
            return Ok(result);
        }
    }
}
