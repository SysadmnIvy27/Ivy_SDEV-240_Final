using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ivy_C__SDEV_Final.Classes
{   
    partial class DatabaseActions : object
    {
        private static string DB_pass = Environment.GetEnvironmentVariable("DB_Pass") ?? throw new Exception("No Environment Variable defined for 'DB_Pass', please define using the database password.");
        public Dictionary<string, object> data = new Dictionary<string, object>();
        private static MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder
        {
            Server = "amapes.port0.org",
            UserID = "Dev",
            Port = 3306,
            Password = DB_pass,
            Database = "SDEV_240_Project"
        };
        private static MySqlConnection connection = new MySqlConnection(builder.ConnectionString);

        public DatabaseActions()
        {
            
        }

        public string Get_User_Data(string name)
        {
            // open connection
            try
            {
                using (connection)
                {
                    connection.Open();

                    Debug.WriteLine("Connection Successful");

                    var command = connection.CreateCommand();
                    command.CommandText = @"SELECT * FROM Users WHERE Username = @user;";
                    command.Parameters.AddWithValue("@user", name);

                    var reader = command.ExecuteReader();

                    var data_accessed = false;
                    while (reader.Read())
                    {
                        string username = reader.GetString("Username");
                        string password = reader.GetString("User_Password");
                        int chip_count = reader.GetInt32("Chip_Count");
                        Debug.WriteLine("User: " + username + " Password: " + password);
                        data.Add("user", name);
                        data.Add("password", password);
                        data.Add("chips", chip_count);
                        data_accessed = true;
                        return "OK";
                    }
                    if (!data_accessed)
                    {
                        Debug.WriteLine("User does not exist in database.");
                        return "NONEXISTENT_USER";
                    }
                }
                return "UNEXPECTED_ERROR";
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("An error occured.");
                Debug.WriteLine(Convert.ToString(ex));
                return "ERROR";
            }
        }

    }
}
