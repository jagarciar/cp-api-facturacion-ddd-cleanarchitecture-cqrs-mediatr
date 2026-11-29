using Microsoft.EntityFrameworkCore;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Infraestructure.Persistence
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
               
                entity.OwnsOne(e => e.Name, name =>
                {
                    name.Property(x => x.Value).IsRequired();
                    name.HasIndex(x => x.Value).IsUnique();
                });
                entity.OwnsOne(e => e.Value, value =>
                {
                    value.Property(x => x.Value).IsRequired();
                    value.Property(x => x.Value).HasPrecision(18, 2);
                });
            });
        }
    }
}
