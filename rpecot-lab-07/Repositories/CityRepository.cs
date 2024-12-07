namespace rpecot_lab_07.Repositories
{
    public class CityRepository
    {

        public List<City> City { get; set; }

        public CityRepository()
        {
            City = new List<City>();

            City.Add(new City(
                residents: new List<string> { "Roko", "Ivan", "Petar" },
                cityname: "Split",
                mayor: "Marko",
                climate: "Sunny",
                datenow: new DateTime(2025, 07, 12)
            ));
        }
    }
}
