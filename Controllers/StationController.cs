using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TrainAppAspNet.Helpers;

namespace TrainAppAspNet.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StationController : ControllerBase
    {
        private readonly WMATAHelper _helper;

        public StationController(WMATAHelper helper)
        {
            _helper = helper;
        }

        [HttpGet("stationList")]
        public async Task<IActionResult> GetStationList([FromQuery] string? line)
        {
            return await _helper.GetStationList(line);
        }

        [HttpGet("stationTimes/{stationCode?}")]
        public async Task<IActionResult> GetStationTimes(string? stationCode)
        {
            if (string.IsNullOrEmpty(stationCode))
                return BadRequest("Station code required");
                
            return await _helper.GetStationTimes(stationCode);
        }

        [HttpGet("apihelpertest")]
        public async Task<IActionResult> ValidateApiKey()
        {
            return await _helper.ValidateApiKey();
        }
    }
}