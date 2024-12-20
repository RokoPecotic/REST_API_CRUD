using rpecot_lab_07.Models;
using rpecot_lab_07.Repositories;

namespace rpecot_lab_07.Logic
{
    public class CityLogic : ICityLogic
    {
        private ICityRepository _cityRepository;

        public CityLogic(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }
        public IEnumerable<City> GetCities()
        {
            return _cityRepository.GetCities();
        }

    }
}
