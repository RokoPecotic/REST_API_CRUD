using rpecot_lab_07.Models;

namespace rpecot_lab_07.Repositories
{
    public interface ICityRepository
    {
        IEnumerable<City> GetCities();
        IEnumerable<City> AddCity(City city);
        IEnumerable<City> DeleteCity(long id);
        IEnumerable<City> UpdateCity(long id, City city);
    }
}
