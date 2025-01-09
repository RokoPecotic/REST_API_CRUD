using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using rpecot_lab_07.Models;
using rpecot_lab_07.Repositories;

namespace rpecot_lab_07.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {

        private ICityRepository _cityRepository;

        public CityController(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        [HttpGet("all")]
        public IEnumerable<City> GetCities()
        {
            return _cityRepository.GetCities();
        }
        [HttpPost("new")]
        public IEnumerable<City> AddNewCity([FromBody] City city)
        {
            return _cityRepository.AddCity(city);
        }
        [HttpDelete("delete/{id}")]
        public IEnumerable<City> DeleteCity([FromRoute] long id)
        {
            return _cityRepository.DeleteCity(id);
        }
        [HttpPost("edit/{id}")]
        public IEnumerable<City> EditCity([FromRoute] long id, [FromBody] City newCity)
        {
            return _cityRepository.UpdateCity(id, newCity);
        }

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
