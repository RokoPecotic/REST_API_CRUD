using rpecot_lab_07.Models;

namespace rpecot_lab_07.Repositories
{
    public interface ICityRepository
    {
        public IEnumerable<City> GetCities();

        public IEnumerable<City> AddCity(City city);

        public IEnumerable<City> DeleteCity(Guid id);

        public IEnumerable<City> UpdateCity(Guid id, City city);
    }
}
