using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TrainAppAspNet.Helpers;

namespace TrainAppAspNet.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TrainController : ControllerBase
    {
        private readonly WMATAHelper _helper;

        public TrainController(WMATAHelper helper)
        {
            _helper = helper;
        }

        [HttpGet("nextTrains/{stationCodes?}")]
        public async Task<IActionResult> GetNextTrains(string? stationCodes)
        {
            if (string.IsNullOrEmpty(stationCodes))
                return BadRequest("Station codes required");
                
            return await _helper.GetNextTrains(stationCodes.Split(',')[0]);
        }
    }
}