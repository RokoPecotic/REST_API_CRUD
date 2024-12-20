using rpecot_lab_07.Models;

namespace rpecot_lab_07.Repositories
{
    public class CityRepository : ICityRepository
    {

        private List<City> City { get; set; }

        public IEnumerable<City> GetCities()
        {
            return City;
        }

        public IEnumerable<City> AddCity(City city)
        {
            City.Add(city);
            return City;
        }

        public IEnumerable<City> DeleteCity(Guid id)
        {
            City = City.Where(x => x.Id != id).ToList();
            return City;
        }

        public IEnumerable<City> UpdateCity(Guid id, City city)
        {
            throw new NotImplementedException();
        }

        public CityRepository()
        {
            City = new List<City>
            {
                new City(
                    new List<string> { "Marko", "Ante", "Stipe" },
                    "Split",
                    "Toni",
                    "Suncano",
                    DateTime.Now,
                    Guid.NewGuid()
                )
            };
        }
    }
}
