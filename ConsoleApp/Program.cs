using Microsoft.Data.SqlClient;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter username: ");
            string username = Console.ReadLine();

            string connectionString = "Server=myServer;Database=myDB;User Id=myUser;Password=myPass;";
            string query = "SELECT * FROM Users WHERE Username = '" + username + "'"; // ❌ Vulnerable to SQL Injection

            using (SqlConnection conn = new(connectionString))
            using (SqlCommand cmd = new(query, conn))
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine(reader["Username"]);
                }
            }
            Console.WriteLine("Hello, World!");
        }
    }
}
