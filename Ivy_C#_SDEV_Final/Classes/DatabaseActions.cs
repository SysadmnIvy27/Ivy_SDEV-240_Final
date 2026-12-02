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
        private static string DB_pass = Environment.GetEnvironmentVariable("DB_Pass") ?? throw new Exception("No Environment Variable defined for 'DB_Pass', please define using the database password.");
        public static Dictionary<string, object> data;

        public static string Get_User_Data(string name)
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

                    Debug.WriteLine("Connection Successful");

                    var command = connection.CreateCommand();
                    command.CommandText = @"SELECT * FROM Users WHERE Username = @user;";
                    command.Parameters.AddWithValue("@user", name);

                    var reader = command.ExecuteReader();

                    var data_accessed = false;
                    while (reader.Read())
                    {
                        string username;
                        string password;
                        int chip_count;
                        username = reader.GetString("Username");
                        password = reader.GetString("User_Password");
                        chip_count = reader.GetInt32("Chip_Count");
                        Debug.WriteLine("User: " + username + " Password: " + password);
                        //data.Add("name", name);
                        //data.Add("password", password);
                        //data.Add("chips", chip_count);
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

/*
public static async void Get_Data()
        {
            var user = "Dylan";
            string pass = Environment.GetEnvironmentVariable("DB_Pass") ?? throw new Exception("No Environment Variable defined for 'DB_Pass', please define using the database password.");
            Debug.WriteLine("Env Password accuired successfully.");
            var builder = new MySqlConnectionStringBuilder
            {
                Server = "amapes.port0.org",
                Port = 3306,
                UserID = "Dev",
                Password = pass,
                Database = "SDEV_240_Project",
            };
            try
            {
                using (MySqlConnection connection = new MySqlConnection(builder.ConnectionString))
                {
                    connection.Open();

                    Debug.WriteLine("Connection Successful");

                    var command = connection.CreateCommand();
                    command.CommandText = @"SELECT * FROM USERS WHERE USERNAME = @user;";
                    command.Parameters.AddWithValue("@user", user);

                    var reader = await command.ExecuteReaderAsync();

                    var data_accessed = false;
                    while (reader.Read())
                    {
                        string username;
                        string password;
                        username = reader.GetString("USERNAME");
                        password = reader.GetString("PASSWORD");
                        Debug.WriteLine("User: " + username + " Password: " + password);
                        data_accessed = true;
                    }
                    if (!data_accessed)
                    {
                        Debug.WriteLine("User does not exist in database.");
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("An error occured.");
                Debug.WriteLine(Convert.ToString(ex));
            }
        }
*/