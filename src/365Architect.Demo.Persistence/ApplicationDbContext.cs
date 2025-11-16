using Microsoft.EntityFrameworkCore;
using _365Architect.Demo.Domain.Entities;

namespace _365Architect.Demo.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 Cấu hình quan hệ 1-nhiều giữa Category và Product
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            // Category luôn tự include Products
            modelBuilder.Entity<Category>()
                .Navigation(c => c.Products)
                .AutoInclude();

            // Product luôn tự include Category
            modelBuilder.Entity<Product>()
                .Navigation(p => p.Category)
                .AutoInclude();
        }
    }
}
