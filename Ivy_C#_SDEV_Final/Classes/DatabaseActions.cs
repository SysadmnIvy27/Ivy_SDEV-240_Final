using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ivy_C__SDEV_Final.Classes
{   
    internal class DatabaseActions
    {
        public string DB_pass = Environment.GetEnvironmentVariable("DB_Pass");
        public Dictionary<string, object> data;

        public string Get_User_Data(string name)
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server = "amapes.port0.org",
                UserID = "Dev",
                Port = 3306,
                Password = DB_pass,
                Database = "SDEV_240_Project"
            };

            // open connection
            try
            {
                using (MySqlConnection connection = new MySqlConnection(builder.ConnectionString))
                {
                    connection.Open();

                    Debug.WriteLine("Connection established");


                }
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("Connection falied. Error: " + ex.Message);
            }

            return "OK";
        }

    }
}
