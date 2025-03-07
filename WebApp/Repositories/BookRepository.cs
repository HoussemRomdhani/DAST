using Microsoft.Data.SqlClient;
using WebApp.Models;

namespace WebApp.Repositories
{
    public class BookRepository
    {
        private readonly string connectionString;
        public BookRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }
        // SQL Injection vulnerability
        public Book? GetBook(string title)
        {
            string query = "SELECT Id, Title FROM Books WHERE Title = '" + title + "'";
            using (SqlConnection conn = new(connectionString))
            using (SqlCommand cmd = new(query, conn))
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                return reader.Read()
                    ? new Book
                    {
                        Id = reader.GetInt32(0),
                        Title = reader.GetString(1)
                    } : null;
            }
        }

        //  Fix: Use Parameterized Queries
        public Book? GetBook1(string title)
        {
            string query = "SELECT Id, Title FROM Books WHERE Title = @Title";
            using (SqlConnection conn = new(connectionString))
            using (SqlCommand cmd = new(query, conn))
            {
                cmd.Parameters.AddWithValue("@Title", title);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                return reader.Read()
                    ? new Book
                    {
                        Id = reader.GetInt32(0),
                        Title = reader.GetString(1)
                    }
                    : null;
            }
        }
    }
}
