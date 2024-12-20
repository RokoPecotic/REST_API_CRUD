using Microsoft.Data.Sqlite;
using rpecot_lab_07.Models;
using System.Data;

namespace rpecot_lab_07.Repositories
{
    public class CitySQLRepository : ICityRepository
    {
        private readonly string _connectionString = "Data Source=C:\\Users\\Public\\Documents\\CityDatabase.db";
        public IEnumerable<City> AddCity(City city)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText =
            @"
                INSERT INTO City (Residents, CityName, Mayor, Climate, DateNow)
                VALUES ($residents, $cityname, $mayor, $climate, $date)";

            command.Parameters.AddWithValue("$residents", city.ResidentsAsString());
            command.Parameters.AddWithValue("$cityname", city.CityName);
            command.Parameters.AddWithValue("$mayor", city.Mayor);
            command.Parameters.AddWithValue("$climate", city.Climate);
            command.Parameters.AddWithValue("$date", city.DateNow);

            _ = command.ExecuteNonQuery();

            return GetCities();
        }
        public IEnumerable<City> DeleteCity(Guid id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText =
            @"
                DELETE FROM City
                WHERE ID = $id";

            command.Parameters.AddWithValue("$id", id);

            _ = command.ExecuteNonQuery();


            return GetCities();
        }

        public IEnumerable<City> GetCities()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText =
            @"SELECT ID, Residents, CityName, Mayor, Climate, DateNow";

            using var reader = command.ExecuteReader();

            var results = new List<City>();
            while (reader.Read())
            {
                var row = new City(
                    id: reader.GetGuid(0),
                    residents: City.ResidentsFromString(reader.GetString(1)),
                    cityname: reader.GetString(2),
                    mayor: reader.GetString(3),
                    climate: reader.GetString(4),
                    datenow: reader.GetDateTime(5)
                );

                results.Add(row);
            }

            return results;
        }

        public IEnumerable<City> UpdateCity(Guid id, City city)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText =
            @"
                UPDATE City
                SET
                    Residents = $residents,
                    CityName = $cityname,
                    Mayor = $mayor,
                    Climate = $climate,
                    DateNow = $date
                WHERE
                    ID = $id;";

            command.Parameters.AddWithValue("$id", id);
            command.Parameters.AddWithValue("$residents", city.ResidentsAsString());
            command.Parameters.AddWithValue("$cityname", city.CityName);
            command.Parameters.AddWithValue("$mayor", city.Mayor);
            command.Parameters.AddWithValue("$climate", city.Climate);
            command.Parameters.AddWithValue("$date", city.DateNow);

            _ = command.ExecuteNonQuery();

            return GetCities();
        }

        public CitySQLRepository()
        {

        }
    }
}
