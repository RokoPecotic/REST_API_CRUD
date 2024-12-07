namespace rpecot_lab_07
{

    public class City
    {

        public City(string resident, string cityname, string mayor, string climate)
        {
            Id = Random.Shared.NextInt64();
            Resident = resident;
            CityName = cityname;
            Mayor = mayor;
            Climate = climate;
        }
        public string Resident { get; set; }

        public string CityName { get; set; }

        public string Mayor { get; set; }

        public string Climate { get; set; }
        public long Id { get; set; }

    }
}
