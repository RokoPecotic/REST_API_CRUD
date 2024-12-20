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

        private CityRepository _cityRepository;

        public CityController(CityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        [HttpGet("all")]
        public IEnumerable<City> GetCities()
        {
            return _cityRepository.City;
        }
        [HttpPost("new")]
        public IEnumerable<City> AddNewCity([FromBody] City city)
        {
            city.Id = Guid.NewGuid();
            _cityRepository.City.Add(city);
            return _cityRepository.City;
        }
        [HttpDelete("delete/{id}")]
        public IEnumerable<City> DeleteCity([FromRoute] Guid id)
        {
            _cityRepository.City = _cityRepository.City.Where(x => x.Id != id).ToList();
            return _cityRepository.City;
        }
        [HttpPost("edit/{id}")]
        public IEnumerable<City> EditCity([FromRoute] Guid id, [FromBody] City newCity)
        {
            var oldCity = _cityRepository.City.FirstOrDefault(x => x.Id == id);

            if (oldCity == null)
            {
                return _cityRepository.City;
            }
    
            oldCity.Residents = newCity.Residents;
            oldCity.CityName = newCity.CityName;
            oldCity.Mayor = newCity.Mayor;
            oldCity.Climate = newCity.Climate;
            oldCity.DateNow = newCity.DateNow;

            return _cityRepository.City;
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
