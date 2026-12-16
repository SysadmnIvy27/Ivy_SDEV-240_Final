using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

/* Augustus Mapes
 * 12/13/26
 * DatabaseActions helper class.
 * 
 * Description:
 *  A helper class to handle database actions, such as creating a user, getting various user data, and setting user data.
 *  
 * Prerequisites:
 * - A local environment variable named "DB_Pass" must be set to the database password for the MySQL database.
 * - This class must be instantiated in order to be used. Example: DatabaseActions DBA = new DatabaseActions();
 * 
 * Usage:
 * - All get methods return a string indicating the status of the operation. "OK" indicates success, "ERROR" indicates a database error, 
 * and "NONEXISTENT_USER" indicates that the user does not exist in the database (only when logging in).
 * - All set methods return a string indicating the status of the operation. "OK" indicates success, "ERROR" indicates a database error.
 * - To retrieve data from the database, the data is stored in a public dictionary named "data". Example: DBA.data["chips"] will return the user's chip count. 
 * The keys for the dictionary are as follows: 
 *   - "user": The user's username.
 *   - "password": The user's password.
 *   - "chips": The user's chip count.
 *   - "m_num": The user's milestone number.
 *   - "m_val": The user's milestone value.
 *   - "Gacha_Cards": The user's gacha cards in JSON format.
 * - The following methods are available:
 *   - Create_User(string name, string password = "Password"): Creates a new user with the specified username and password. Returns "OK" if successful, "ERROR" if there was a database error.
 *   - Get_User_Data(string name): Retrieves the user's data from the database and stores it in the "data" dictionary. Returns "OK" if successful, "NONEXISTENT_USER" if the user does not exist, "ERROR" if there was a database error.
 *   - Get_User_Chips(): Retrieves the user's chip count from the database and stores it in the "data" dictionary. Returns "OK" if successful, "NONEXISTENT_USER" if the user does not exist, "ERROR" if there was a database error.
 *   - Get_User_Cards(): Retrieves the user's gacha cards from the database and stores it in the "data" dictionary. Returns "OK" if successful, "NONEXISTENT_USER" if the user does not exist, "ERROR" if there was a database error.
 *   - Set_User_Cards(string json): Sets the user's gacha cards in the database to the specified JSON string. Returns "OK" if successful, "ERROR" if there was a database error.
 *   - Set_User_Chips(int chips): Sets the user's chip count in the database to the specified value. Returns "OK" if successful, "ERROR" if there was a database error.
 *   - Set_User_Milestone_Value(int chips): Sets the user's milestone value in the database to the specified value, and increments the milestone number by 1. Returns "OK" if successful, "ERROR" if there was a database error.
 * - An example of how to use this class to retrieve the users' chip count is as follows:
 *  if (Program.online) // Check if the user is not a guest user
 *  {
 *      DatabaseActions DBA = new DatabaseActions(); // Instantiate the class
 *      var status = DBA.Get_User_Chips(); // Get the user's chip count from the database
 *      if (status == "OK") // Check if the operation was successful
 *      {
 *          chips = Convert.ToInt32(DBA.data["chips"]); // Retrieve the chip count from the "data" dictionary
 *      }
 *  }
 * - Another example of how to use this class to set the users' gacha cards is as follows:
 *  /// The following segment needs System.Text.Json to work, either a Nuget package is needed or a port to .NET 10.
 *  /// A Nuget package is currently installed, and has fixed the issue. The following code in an example on how to access the database and get / set json.
 *  DatabaseActions DBA = new DatabaseActions();
 *  if (Program.online)
 *  {
 *       var status = DBA.Get_User_Cards();
 *       if (status == "OK")
 *       {
 *           var gacha_cards = Convert.ToString(DBA.data["Gacha_Cards"]);
 *           Debug.WriteLine(gacha_cards);
 *       }
 *   }
*/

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
                    command.CommandText = @"INSERT INTO Users (Username, User_Password) VALUES (@u, @p);";
                    command.Parameters.AddWithValue("@u", name);
                    command.Parameters.AddWithValue("@p", password);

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
