namespace rpecot_lab_07
{

    public class City
    {

        public City(List<string> residents, string cityname, string mayor, string climate, DateTime datenow)
        {
            Id = Guid.NewGuid();
            Residents = residents ?? new List<string>();
            CityName = cityname;
            Mayor = mayor;
            Climate = climate;
            DateNow = datenow;
        }
        public List<string> Residents { get; set; }

        public string CityName { get; set; }

        public string Mayor { get; set; }

        public string Climate { get; set; }

        public Guid Id { get; set; }

        public DateTime DateNow { get; set; }   
    }
}
