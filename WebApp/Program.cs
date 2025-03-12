using Microsoft.AspNetCore.Authentication.Cookies;
using WebApp.Repositories;
using WebApp.Services;

namespace WebApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Fix : Use environment variables or secret management tools

        string connectionstring = builder.Configuration.GetConnectionString("DefaultConnection")!;

        builder.Services.AddSingleton(new RoleRepository(connectionstring));
        builder.Services.AddSingleton(new UserRepository(connectionstring));

        builder.Services.AddSingleton(new BookRepository(connectionstring));

        builder.Services.AddSingleton<UserService>();
        builder.Services.AddSingleton<BookService>();

        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
            options.LoginPath = "/Auth/Login";
            options.LogoutPath = "/Auth/Logout";
            options.AccessDeniedPath = "/Auth/AccessDenied";
        });

        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
        }
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapStaticAssets();

        app.UseRouting();


        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        using (var scope = app.Services.CreateScope())
        {
            var initializer = scope.ServiceProvider.GetRequiredService<UserService>();
              initializer.RegisterAdmin("admin", "admin"); 
        }
        app.Run();
    }
}

