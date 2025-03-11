using Microsoft.Data.SqlClient;
using WebApp.Models;

namespace WebApp.Repositories;

public class BookRepository
{
    private readonly string connectionString;
    public BookRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public void Add(Book book)
    {
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            var query = @"INSERT INTO Books (Title, Author, Genre, Year) VALUES (@Title, @Author, @Genre, @Year);";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Title", book.Title);
                command.Parameters.AddWithValue("@Author", book.Author);
                command.Parameters.AddWithValue("@Genre", book.Genre);
                command.Parameters.AddWithValue("@Year", book.Year);
                command.ExecuteNonQuery();
            }
        }
    }

    public Book? Get(string title, string author)
    {
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            var query = @"SELECT Id, Title, Author, Genre, Year FROM Books WHERE Title = @Title AND Author = @Author;";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Title", title);
                command.Parameters.AddWithValue("@Author", author);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Book
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Author = reader.GetString(2),
                            Genre = reader.GetString(3),
                            Year = reader.GetInt32(4)
                        };
                    }
                }
            }
        }

        return null;
    }

    public void Update(Book book)
    {
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            var query = @"UPDATE Books SET Title = @Title, Author = @Author, Genre = @Genre, Year = @Year WHERE Id = @Id;";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", book.Id);
                command.Parameters.AddWithValue("@Title", book.Title);
                command.Parameters.AddWithValue("@Author", book.Author);
                command.Parameters.AddWithValue("@Genre", book.Genre);
                command.Parameters.AddWithValue("@Year", book.Year);
                command.ExecuteReader();
            }
        }
    }

    public void Delete(int id)
    {
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            var query = @"DELETE FROM Books WHERE Id = @Id;";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteReader();
            }
        }
    }

    public Book? GetById(int id)
    {
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            var query = @"SELECT Id, Title, Author, Genre, Year FROM Books WHERE Id = @Id;";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Book
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Author = reader.GetString(2),
                            Genre = reader.GetString(3),
                            Year = reader.GetInt32(4)
                        };
                    }
                }
            }
        }

        return null;
    }

    public IEnumerable<Book> GetAll()
    {
        var result = new List<Book>();
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            var query = @"SELECT Id, Title, Author, Genre, Year FROM Books;";
            using (var command = new SqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    result.Add(new Book
                    {
                        Id = reader.GetInt32(0),
                        Title = reader.GetString(1),
                        Author = reader.GetString(2),
                        Genre = reader.GetString(3),
                        Year = reader.GetInt32(4)
                    });
                }
            }
        }
        return result;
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
