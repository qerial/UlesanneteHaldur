using Microsoft.EntityFrameworkCore;
using Ulesannete.Data;

namespace UlesanneteHaldur
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Enable MVC
            builder.Services.AddControllersWithViews();

            // Database
            builder.Services.AddDbContext<HaldurContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("HaldurContext")));

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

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