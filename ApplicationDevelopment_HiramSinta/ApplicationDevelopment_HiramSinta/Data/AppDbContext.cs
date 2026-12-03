using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ApplicationDevelopment_HiramSinta.Models;

namespace ApplicationDevelopment_HiramSinta.Data
{
    public class AppDbContext : IdentityDbContext<UserModel>
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<RequestsModel> Requests { get; set; }
    }
}
