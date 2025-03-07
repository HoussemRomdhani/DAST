using Microsoft.Data.SqlClient;

namespace WebApp
{
    public class Program
    {
        public static void Main(string[] args)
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
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
