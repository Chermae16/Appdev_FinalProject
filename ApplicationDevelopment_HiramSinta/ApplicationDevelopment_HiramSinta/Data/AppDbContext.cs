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
        public DbSet<Item> Item => Set<Item>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<BorrowModel> Borrows { get; set; }
        public DbSet<AssistModel> Assist { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AssistModel>()
                .HasOne(a => a.Request)
                .WithMany()
                .HasForeignKey(a => a.RequestId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}