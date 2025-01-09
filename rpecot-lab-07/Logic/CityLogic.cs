using rpecot_lab_07.Models;
using rpecot_lab_07.Repositories;
using System.Text.RegularExpressions;

namespace rpecot_lab_07.Logic
{
    public class CityLogic : ICityLogic
    {
        private readonly ICityRepository _cityRepository;

        public CityLogic(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        private bool IsCityNameValid(string cityName)
        {
            var cityNameRegex = @"^[a-zA-Z\s]+$";
            return !string.IsNullOrWhiteSpace(cityName) && Regex.IsMatch(cityName, cityNameRegex);
        }

        private bool IsMayorValid(string mayor)
        {
            var mayorRegex = @"^[a-zA-Z\s]+$";
            return !string.IsNullOrWhiteSpace(mayor) && Regex.IsMatch(mayor, mayorRegex);
        }

        private bool IsResidentsValid(List<string> residents)
        {
            return residents != null && residents.Count >= 3;
        }

        private bool IsClimateValid(string climate)
        {
            var validClimates = new List<string> { "Sunny", "Rainy", "Cloudy", "Windy", "Hot", "Cold", "Warm" };
            return validClimates.Contains(climate);
        }

        private bool IsMayorValidForCity(City city)
        {
            if (string.IsNullOrWhiteSpace(city.Mayor))
            {
                throw new InvalidOperationException("A city must have a mayor.");
            }

            return true;
        }

        public IEnumerable<City> GetCities()
        {
            return _cityRepository.GetCities();
        }

        public IEnumerable<City> AddCity(City city)
        {
            if (!IsCityNameValid(city.CityName))
                throw new ArgumentException("City must only contain letters and spaces.");

            if (!IsMayorValid(city.Mayor))
                throw new ArgumentException("Mayor must only contain letters and spaces.");

            if (!IsResidentsValid(city.Residents))
                throw new ArgumentException("City must have at least 3 residents.");

            if (!IsClimateValid(city.Climate))
                throw new ArgumentException("Climate can be: Sunny, Rainy, Cloudy, Windy, Hot, Cold, Warm.");

            IsMayorValidForCity(city);

            _cityRepository.AddCity(city);
            return _cityRepository.GetCities();
        }

        public IEnumerable<City> DeleteCity(long id)
        {
            var cities = _cityRepository.GetCities().ToList();
            var cityToDelete = cities.FirstOrDefault(c => c.Id == id);

            if (cityToDelete == null)
                throw new KeyNotFoundException("City not found.");

            _cityRepository.DeleteCity(id);
            return _cityRepository.GetCities();
        }

        public IEnumerable<City> UpdateCity(long id, City updatedCity)
        {
            var cities = _cityRepository.GetCities().ToList();
            var cityToUpdate = cities.FirstOrDefault(c => c.Id == id);

            if (cityToUpdate == null)
                throw new KeyNotFoundException("City not found.");

            if (!IsCityNameValid(updatedCity.CityName))
                throw new ArgumentException("City must only contain letters and spaces.");

            if (!IsMayorValid(updatedCity.Mayor))
                throw new ArgumentException("Mayor must only contain letters and spaces.");

            if (!IsResidentsValid(updatedCity.Residents))
                throw new ArgumentException("City must have at least 3 residents.");

            if (!IsClimateValid(updatedCity.Climate))
                throw new ArgumentException("Climate can be: Sunny, Rainy, Cloudy, Windy, Hot, Cold, Warm.");

            IsMayorValidForCity(updatedCity);

            _cityRepository.UpdateCity(id, updatedCity);
            return _cityRepository.GetCities();
        }
    }
}
