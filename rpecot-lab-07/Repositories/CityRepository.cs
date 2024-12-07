namespace rpecot_lab_07.Repositories
{
    public class CityRepository
    {

        public List<City> City { get; set; }

        public CityRepository()
        {
            City = new List<City>();

            City.Add(new City("", "", "",""));
        }
    }
}
