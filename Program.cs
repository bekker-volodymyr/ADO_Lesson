using Microsoft.Data.SqlClient;

namespace ADO_Lesson
{
    public class Program
    {
        private const string _connectionString = @"
                Data Source=(localdb)\MSSQLLocalDB;
                Initial Catalog=ADO_Lesson_DB;
                Integrated Security=True;TrustServerCertificate=True;
            ";

        static void Main(string[] args)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            connection.Open();

            //SetupDatabase(connection);

            //RegisterUser(connection);

            //ShowUsers(connection);
            //FindUsersByName(connection);
            FindUsersByName_Safe(connection);
        }

        private static void FindUsersByName_Safe(SqlConnection connection)
        {
            Console.Write("Enter your search query: ");
            string search = Console.ReadLine();

            string query = @"
                SELECT Id, Username, RegistrationDate
                FROM Users
                WHERE Username LIKE '%@searchQuery%';";

            Console.WriteLine($"[DEBUG] Executing query: {query}");

            using SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.Add(new SqlParameter("@searchQuery", search));

            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                Console.WriteLine("Users: ");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Id"]}. {reader["Username"]} -- {reader["RegistrationDate"]:d}");
                }
            }
            else
            {
                Console.WriteLine("No users in DB");
            }
        }

        private static void FindUsersByName(SqlConnection connection)
        {
            Console.Write("Enter your search query: ");
            string search = Console.ReadLine();

            string query = @"
                SELECT Id, Username, RegistrationDate
                FROM Users
                WHERE Username LIKE '%" + search + "%';";

            Console.WriteLine($"[DEBUG] Executing query: {query}");

            using SqlCommand cmd = new SqlCommand(query, connection);

            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                Console.WriteLine("Users: ");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Id"]}. {reader["Username"]} -- {reader["RegistrationDate"]:d}");
                }
            }
            else
            {
                Console.WriteLine("No users in DB");
            }
        }

        private static void ShowUsers(SqlConnection connection)
        {
            string query = @"SELECT Id, Username, RegistrationDate FROM Users;";

            using SqlCommand cmd = new SqlCommand(query, connection);

            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                Console.WriteLine("Users: ");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Id"]}. {reader["Username"]} -- {reader["RegistrationDate"]:d}");
                }
            }
            else
            {
                Console.WriteLine("No users in DB");
            }
        }

        private static void RegisterUser(SqlConnection connection)
        {
            Console.Write("Enter your username: ");
            string username = Console.ReadLine();

            string query = $"INSERT INTO Users(Username) VALUES ('{username}');";

            try
            {
                using SqlCommand cmd = new SqlCommand(query, connection);
                cmd.ExecuteNonQuery();

                Console.WriteLine("User Register success!");
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static void SetupDatabase(SqlConnection connection)
        {
            string query = @"
                CREATE TABLE Users (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Username NVARCHAR(50) UNIQUE NOT NULL,
                    RegistrationDate DATE DEFAULT GETDATE()
                );
            ";

            try
            {
                using SqlCommand cmd = new SqlCommand(query, connection);
                cmd.ExecuteNonQuery();
            }
            catch(SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
