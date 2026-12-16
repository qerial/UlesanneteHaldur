
using Microsoft.EntityFrameworkCore;
using Ulesannete.Data;

namespace UlesanneteHaldur
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register services
            builder.Services.AddRazorPages();

            // Register Entity Framework Core
            builder.Services.AddDbContext<HaldurContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("HaldurContext"))); 
            
            var app = builder.Build();

            // Configure HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
