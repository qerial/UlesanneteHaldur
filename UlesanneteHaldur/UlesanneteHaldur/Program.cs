
using Microsoft.EntityFrameworkCore;
using Ulesannete.Data;
using Ulesannete.Core.ServiceInterface;
using Ulesannete.ApplicationServices.Services;

namespace UlesanneteHaldur
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Enable MVC
            builder.Services.AddControllersWithViews();

            // Register Haldur service
            builder.Services.AddScoped<IHaldurServices, HaldurServices>();

            // Database connection
            builder.Services.AddDbContext<HaldurContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("HaldurContext")));

            var app = builder.Build();

            // Configure error handling
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // Middleware
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthorization();

            // MVC routing
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
