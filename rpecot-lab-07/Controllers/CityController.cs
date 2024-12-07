using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace rpecot_lab_07.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {

        [HttpGet("route/{residentName}/{cityName}")]
        public IActionResult GetFromRoute([FromRoute] string residentName, [FromRoute] string cityName)
        {
            string response = $"Resident {residentName} lives in {cityName} City :: from route";
            return Ok(response);
        }
        [HttpGet("query")]
        public IActionResult GetFromQuery([FromQuery] string residentName, [FromQuery] string cityName)
        {
            string response = $"Resident {residentName} lives in {cityName} City :: from query";
            return Ok(response);
        }
        [HttpPost("body")]
        public IActionResult GetFromBody([FromBody] City name)
        {
            string response = $"Hello from {name.CityName} City!";
            return Ok(response);
        }
    }
}
