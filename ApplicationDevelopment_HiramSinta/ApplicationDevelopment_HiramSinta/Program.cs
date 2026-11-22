using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ApplicationDevelopment_HiramSinta.Models;
using ApplicationDevelopment_HiramSinta.Data;

namespace ApplicationDevelopment_HiramSinta
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            //To connect to database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            //Identity Settings?
            builder.Services.AddIdentity<UserModel, IdentityRole>(options =>
            {
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireDigit = false;
                options.User.RequireUniqueEmail = true;
            })
                .AddEntityFrameworkStores<AppDbContext>() //Connects Identity to Database?
                .AddDefaultTokenProviders(); //Needed for Forgot Password

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            //app.UseAuthentication(); wala pa sa tutorial hintay lol
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}") //Changed to Login
                .WithStaticAssets();

            app.Run();
        }
    }
}
