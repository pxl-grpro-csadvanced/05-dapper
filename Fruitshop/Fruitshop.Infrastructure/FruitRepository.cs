using Dapper;
using Fruitshop.Domain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fruitshop.Infrastructure
{
    public class FruitRepository
    {
        const string ConnectionString = "Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=FruitDb;Data Source=.\\sqlexpress;TrustServerCertificate=True";

        public IEnumerable<Fruit> LoadAllFruits()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                return connection.Query<Fruit>("SELECT * FROM Fruits");
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                return connection.Execute("DELETE FROM Fruits WHERE Id = @id", new { id = id }) == 1;
            }
        }

        public bool Update(Fruit fruit)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                return connection.Execute("UPDATE Fruits SET Name = @name, Color = @color, Season = @season WHERE Id = @id", fruit) == 1;
            }
        }

        public bool Add(Fruit fruit)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                return connection.Execute("INSERT INTO Fruits (Id, Name, Color, Season) VALUES (@id, @name, @color, @season)", new { id = GetNextId(), name = fruit.Name, color = fruit.Color, season = fruit.Season }) == 1;
            }
        }

        private int GetNextId()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                return connection.ExecuteScalar<int>("SELECT MAX(Id) FROM Fruits") + 1;
            }
        }
    }
}
