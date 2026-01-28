using LiveTest_Product_CRUD_Mini_Application.Models;
using Microsoft.EntityFrameworkCore;

namespace LiveTest_Product_CRUD_Mini_Application.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)

        : base(options)

        {

        }

        // TODO: Add DbSet here
        public DbSet<Product> Products { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {

            modelBuilder.Entity<Product>()

                .Property(p => p.Price)

                .HasPrecision(18, 2);

        }
    }
}
