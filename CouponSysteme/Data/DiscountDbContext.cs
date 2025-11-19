using Microsoft.EntityFrameworkCore;

namespace CouponSysteme.Data
{
    public class DiscountDbContext : DbContext
    {
        public DbSet<DiscountCode> Codes { get; set; }

        public DiscountDbContext(DbContextOptions<DiscountDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<DiscountCode>()
                .HasIndex(c => c.Code)
                .IsUnique();


            modelBuilder.Entity<DiscountCode>()
                .Property(c => c.Code)
                .HasMaxLength(8);
        }
    }
}
