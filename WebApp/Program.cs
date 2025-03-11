using WebApp.Repositories;
using WebApp.Services;

namespace WebApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Fix : Use environment variables or secret management tools
        builder.Services.AddSingleton(new BookRepository(builder.Configuration.GetConnectionString("DefaultConnection")!));
        builder.Services.AddSingleton(new UserRepository(builder.Configuration.GetConnectionString("DefaultConnection")!));
        builder.Services.AddSingleton<BookService>();

        // Security Misconfiguration & Hardcoded credentials
        //string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=admin;Database=bookStore";
        //builder.Services.AddSingleton(new BookRepository(connectionString));
        //builder.Services.AddSingleton(new UserRepository(connectionString));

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

