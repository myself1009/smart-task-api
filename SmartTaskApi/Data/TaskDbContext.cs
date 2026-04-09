using Microsoft.EntityFrameworkCore;
using SmartTaskApi.Models;

namespace SmartTaskApi.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<BookInventory> BookInventory { get; set; }
        public DbSet<BookSales> BookSales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired();
                entity.Property(e => e.Description).IsRequired();
                entity.Property(e => e.Priority).HasMaxLength(50);
                entity.Property(e => e.Summary).HasMaxLength(500);
            });

            modelBuilder.Entity<BookInventory>(entity =>
            {
                entity.ToTable("BookInventory");
                entity.HasKey(e => e.BookID);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
            });

            modelBuilder.Entity<BookSales>(entity =>
            {
                entity.ToTable("BookSales");
                entity.HasKey(e => e.SaleID);
                entity.Property(e => e.SaleDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.TotalAmount).HasComputedColumnSql("[QuantitySold] * [UnitPrice]", stored: true);

                entity.HasOne(e => e.Book)
                    .WithMany(b => b.BookSales)
                    .HasForeignKey(e => e.BookID)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
