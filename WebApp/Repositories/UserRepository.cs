using Microsoft.Data.SqlClient;
using WebApp.Models;

namespace WebApp.Repositories;

public class UserRepository
{
    private readonly string connectionString;
    public UserRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }
    public User? GetUser(int userId)
    {
        User? user = null;

        using (SqlConnection conn = new(connectionString))
        {
            
            string query = @"
                SELECT u.Id, u.Username, u.FirstName, u.LastName, u.Email, 
                       a.Street, a.City, a.State, a.PostalCode, a.Country
                FROM Users u
                LEFT JOIN Addresses a ON u.Id = a.UserId
                WHERE u.Id = @UserId";

            using (SqlCommand cmd = new(query, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@UserId", userId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new User
                        {
                            Id = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            FirstName = reader.GetString(2),
                            LastName = reader.GetString(3),
                            Email = reader.GetString(4),
                            Address = reader.IsDBNull(5) ? null : new Address
                            {
                                Street = reader.GetString(5),
                                City = reader.GetString(6),
                                State = reader.GetString(7),
                                PostalCode = reader.GetString(8),
                                Country = reader.GetString(9)
                            }
                        };
                    }
                }
            }
        }

        return user;
    }

    public void CreateUser(User user)
    {
    }

    internal User? GetUser(string email, string password)
    {
        throw new NotImplementedException();
    }
}
