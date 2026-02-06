using DistributedSessionMVC.Middlewares;
using DistributedSessionMVC.Models;
using DistributedSessionMVC.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace DistributedSessionMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            // Add services to the container.
            builder.Services.AddControllersWithViews();


            // DbContext
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString(name: "DefaultConnection")) );

            // Identity
            builder.Services.AddIdentity<User, IdentityRole>(options =>
            {
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            // Distributed SQL Server Session
            builder.Services.AddDistributedSqlServerCache(options =>
            {
            options.ConnectionString = builder.Configuration.GetConnectionString(name: "DefaultConnection");
                options.SchemaName = "dbo";
                options.TableName = "DistributedCaches";
            });

            // Session
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromDays(value: 1);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });





            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();


            app.UseAuthentication();

            app.UseAuthorization();
            app.UseSession();

            app.UseMiddleware<SessionAuthMiddleware>();


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
