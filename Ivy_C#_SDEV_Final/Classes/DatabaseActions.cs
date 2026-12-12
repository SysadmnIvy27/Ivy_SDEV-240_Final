using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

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

        public DatabaseActions()
        {
            Debug.WriteLine("Database actions class instance created.");
        }

        public string Create_User(string name, string password = "Password")
        {
            MySqlConnection connection = new MySqlConnection(builder.ConnectionString);
            try
            {
                using (connection)
                {
                    connection.Open();

                    Debug.WriteLine("Connection Successful");

                    var command = connection.CreateCommand();
                    command.CommandText = @"INSERT INTO Users (Username, User_Password, Chip_Count) VALUES (@u, @p, @c);";
                    command.Parameters.AddWithValue("@u", name);
                    command.Parameters.AddWithValue("@p", password);
                    command.Parameters.AddWithValue("@c", 500);

                    command.ExecuteNonQuery();

                    return "OK";
                }
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("An error occured.");
                Debug.WriteLine(Convert.ToString(ex));
                return "ERROR";
            }
        } 
        public string Get_User_Data(string name)
        {
            MySqlConnection connection = new MySqlConnection(builder.ConnectionString);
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
                        int milestone_number = reader.GetInt32("Milestone_number");
                        int milestone_value = reader.GetInt32("Milestone_value");

                        Debug.WriteLine("User: " + username + " Password: " + password);
                        data.Add("user", name);
                        data.Add("password", password);
                        data.Add("chips", chip_count);
                        data.Add("m_num", milestone_number);
                        data.Add("m_val", milestone_value);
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

        public string Get_User_Chips()
        {
            MySqlConnection connection = new MySqlConnection(builder.ConnectionString);
            // open connection
            try
            {
                using (connection)
                {
                    connection.Open();

                    Debug.WriteLine("Connection Successful");

                    var command = connection.CreateCommand();
                    command.CommandText = @"SELECT Chip_Count FROM Users WHERE Username = @user;";
                    command.Parameters.AddWithValue("@user", Program.username);

                    var reader = command.ExecuteReader();

                    var data_accessed = false;
                    while (reader.Read())
                    {
                        int chip_count = reader.GetInt32("Chip_Count");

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

        public string Get_User_Cards()
        {
            MySqlConnection connection = new MySqlConnection(builder.ConnectionString);
            // open connection
            try
            {
                using (connection)
                {
                    connection.Open();

                    Debug.WriteLine("Connection Successful");

                    var command = connection.CreateCommand();
                    command.CommandText = @"SELECT Gacha_Cards FROM Users WHERE Username = @user;";
                    command.Parameters.AddWithValue("@user", Program.username);

                    var reader = command.ExecuteReader();

                    var data_accessed = false;
                    while (reader.Read())
                    {
                        string json = reader.GetString("Gacha_Cards");

                        data.Add("Gacha_Cards", json);
                        data_accessed = true;
                        Debug.WriteLine("Retrieved json text: " + json + " for user " + Program.username);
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

        public string Set_User_Cards(string json)
        {
            MySqlConnection connection = new MySqlConnection(builder.ConnectionString);
            try
            {
                using (connection)
                {
                    connection.Open();

                    Debug.WriteLine("Connection Successful");

                    var command = connection.CreateCommand();
                    command.CommandText = @"UPDATE Users SET Gacha_Cards = @j WHERE Username = @u;";
                    command.Parameters.AddWithValue("@j", json);
                    command.Parameters.AddWithValue("@u", Program.username);

                    command.ExecuteNonQuery();

                    return "OK";
                }
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("An error occured.");
                Debug.WriteLine(Convert.ToString(ex));
                return "ERROR";
            }
        }

        public string Set_User_Chips(int chips)
        {
            MySqlConnection connection = new MySqlConnection(builder.ConnectionString);
            try
            {
                using (connection)
                {
                    connection.Open();

                    Debug.WriteLine("Connection Successful");

                    var command = connection.CreateCommand();
                    command.CommandText = @"UPDATE Users SET Chip_Count = @v WHERE Username = @u;";
                    command.Parameters.AddWithValue("@v", chips);
                    command.Parameters.AddWithValue("@u", Program.username);

                    command.ExecuteNonQuery();

                    return "OK";
                }
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("An error occured.");
                Debug.WriteLine(Convert.ToString(ex));
                return "ERROR";
            }
        }
        public string Set_User_Milestone_Value(int chips)
        {
            int chips_rounded = Convert.ToInt32(((Math.Round((chips * 1.7) / 10)) - (Math.Round((chips * 1.7) / 10)) % 5) * 10);
            MySqlConnection connection = new MySqlConnection(builder.ConnectionString);
            try
            {
                using (connection)
                {
                    connection.Open();

                    Debug.WriteLine("Connection Successful");

                    var command = connection.CreateCommand();
                    command.CommandText = @"UPDATE Users SET Milestone_Number = Milestone_Number + 1, Milestone_Value = @v WHERE Username = @u;";
                    command.Parameters.AddWithValue("@v", chips_rounded);
                    command.Parameters.AddWithValue("@u", Program.username);

                    command.ExecuteNonQuery();

                    return "OK";
                }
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
