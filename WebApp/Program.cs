using WebApp.Repositories;

namespace WebApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Fix : Use environment variables or secret management tools
        builder.Services.AddSingleton(new BookRepository(builder.Configuration.GetConnectionString("DefaultConnection")!));
        builder.Services.AddSingleton(new UserRepository(builder.Configuration.GetConnectionString("DefaultConnection")!));

        // Security Misconfiguration & Hardcoded credentials
        builder.Services.AddSingleton(new BookRepository("Host=localhost;Port=5432;Username=postgres;Password=admin;Database=bookStore"));
        builder.Services.AddSingleton(new UserRepository("Host=localhost;Port=5432;Username=postgres;Password=admin;Database=bookStore"));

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

