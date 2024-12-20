using rpecot_lab_07.Models;

namespace rpecot_lab_07.Logic
{
    public interface ICityLogic
    {
        public IEnumerable<City> GetCities();

        public IEnumerable<City> AddCity(City city);

        public IEnumerable<City> DeleteCity(Guid id);

        public IEnumerable<City> UpdateCity(Guid id, City city);

    }
}
