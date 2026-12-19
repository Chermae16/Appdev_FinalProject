using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ApplicationDevelopment_HiramSinta.Models;
using ApplicationDevelopment_HiramSinta.Data;

namespace ApplicationDevelopment_HiramSinta
{
    public class Program
    {
        public static async Task Main(string[] args) //Changed to async for the admin stuff below
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            //Identity Settings
            builder.Services.AddIdentity<UserModel, IdentityRole>(options =>
            {
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireDigit = false;
                options.User.RequireUniqueEmail = true;
            })
                .AddEntityFrameworkStores<AppDbContext>() //Connects Identity to Database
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

            //Creating Admin Role and Account
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UserModel>>();

                //Creates "Admin" role if it doesn't exist
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                //Creates a default Admin account if it doesn't exist
                var adminEmail = "Adm1n_@gmail.com";
                var adminUser = await userManager.FindByEmailAsync(adminEmail);

                if (adminUser == null)
                {
                    adminUser = new UserModel { UserName = "ADMIN-0001-MN-0", Email = adminEmail, StudentId = "ADMIN-0001-MN-0", EmailConfirmed = true, AccountStatus = "Approved" };
                    await userManager.CreateAsync(adminUser, "Admin@HiramSinta");
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            app.Run();
        }
    }
}
