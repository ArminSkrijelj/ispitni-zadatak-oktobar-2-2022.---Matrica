using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows;

namespace Narandza___matrica
{
    public class DB
    {
        private SqlConnection connection = new SqlConnection();
        private SqlCommand command;
        public DB()
        {
            connection.ConnectionString =
                "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Ispitni zadatak - Narandza;Integrated Security=True;TrustServerCertificate=True;";
            command = connection.CreateCommand();
        }

        public void SnimanjePodataka(Narandza narandza)
        {
            try
            {
            connection.Open();
                int h = narandza.Healthy ? 1 : 0;
                command.CommandText = $"INSERT INTO Narandza VALUES ({h}, '{narandza.Badge}', {narandza.Id})";
                command.ExecuteNonQuery();
                connection.Close();
            } catch (Exception ex)
            {
                if(connection != null)
                    connection.Close();
                MessageBox.Show("Doslo je do greske: " + ex);
            }   
        }

        public void ObrisiSveNarandze()
        {
            try
            {
                connection.Open();
                command.CommandText = "DELETE FROM Narandza";
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                if (connection != null)
                    connection.Close();
                MessageBox.Show("Doslo je do greske: " + ex.Message);
            }
        }

    }
}
