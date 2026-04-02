using Emberek_Project.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emberek_Project.Data
{
    public class ABKezelo
    {
        #region Adattagok
        SqlConnection connection;
        SqlCommand command;
        private readonly string connectionString;
        #endregion

        #region Alprogramok
        public ABKezelo(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public List<Emberek> GetEmberek()
        {
            List<Emberek> lista = new List<Emberek>();

            using (connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Emberek";

                using(command = new SqlCommand(query, connection))
                using(SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Emberek()
                        {
                            Id = (int)reader["Id"],
                            Nev = reader["Nev"].ToString(),
                            SzulIdo = (DateTime)reader["SzulIdo"],
                            SulyKg = (double)reader["SulyKg"],
                            MagassagCm = (double)reader["MagassagCm"]
                        });
                    }

                }
            }

            return lista;
        }

        public void AddEmber(Emberek uj)
        {
            try
            {

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand())
                    {
                        command.Connection = connection;

                        command.CommandText = "INSERT INTO Emberek (Nev, SzulIdo, SulyKg, MagassagCm) VALUES (@nev, @szulIdo, @sulyKg, @magassagCm)";

                        command.Parameters.AddWithValue("@nev", uj.Nev);
                        command.Parameters.AddWithValue("@szulIdo", uj.SzulIdo);
                        command.Parameters.AddWithValue("@sulyKg", uj.SulyKg);
                        command.Parameters.AddWithValue("@magassagCm", uj.MagassagCm);

                        command.ExecuteNonQuery();
                    }
                }

            }
            catch(Exception ex)
            {
                throw new ABKivetel("Sikertelen hozzáadás!", ex);
            }
        }
        public void UpdateEmber(Emberek update)
        {
            try
            {
                using(connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (command = new SqlCommand())
                    {
                        command.Connection = connection;

                        command.CommandText = "UPDATE Emberek SET Nev = @nev, SzulIdo = @szulIdo, SulyKg = @sulyKg, MagassagCm = @magassagCm WHERE Id = @id";

                        command.Parameters.AddWithValue("@id", update.Id);
                        command.Parameters.AddWithValue("@nev", update.Nev);
                        command.Parameters.AddWithValue("@szulIdo", update.SzulIdo);
                        command.Parameters.AddWithValue("@sulyKg", update.SulyKg);
                        command.Parameters.AddWithValue("@magassagCm", update.MagassagCm);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch(Exception ex)
            {
                throw new ABKivetel("Sikertelen módosítás!", ex);
            }
        }
        public void DeleteEmber(int id)
        {
            try
            {
                using (connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (command = new SqlCommand())
                    {
                        command.Connection = connection;
                        command.CommandText = "DELETE FROM Emberek WHERE Id = @id";
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch(Exception ex)
            {
                throw new ABKivetel("Sikertelen törlés!", ex);
            }
        }
        #endregion
    }
}
