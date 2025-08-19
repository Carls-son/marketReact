using Microsoft.AspNetCore.Mvc;
using Server.Services; // <- important!
using Server.Models;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StocksController : ControllerBase
    {
        private readonly MarketstockService _marketstockService;

        public StocksController(MarketstockService marketstockService)
        {
            _marketstockService = marketstockService;
        }

        [HttpGet("eod")]
        public async Task<IActionResult> GetEndOfDay([FromQuery] string symbols)
        {
            var data = await _marketstockService.GetEndOfDayDataAsync(symbols);
            if (data is null)
            {
                return Ok(new { message = "No data found" });
            }
            return Ok(data);
        }
    }
}
