using ApplicationDevelopment_HiramSinta.Models;
using Microsoft.EntityFrameworkCore;

namespace ApplicationDevelopment_HiramSinta.Data
{
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }

            public DbSet<Item> Products => Set<Item>();

        public DbSet<Item> Item {get; set;}
        }
}
