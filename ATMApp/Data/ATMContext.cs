using Microsoft.EntityFrameworkCore;
using ATMApp.Models;

namespace ATMApp.Data
{
    public class ATMContext : DbContext
    {
        public ATMContext(DbContextOptions<ATMContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Bank> Banks { get; set; }
        public DbSet<TransactionHistory> TransactionHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User -> Cards (one-to-many)
            modelBuilder.Entity<Card>()
                .HasOne(c => c.User)
                .WithMany(u => u.Cards)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User -> TransactionHistories (one-to-many)
            modelBuilder.Entity<TransactionHistory>()
                .HasOne(t => t.User)
                .WithMany(u => u.TransactionHistories)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Phone noyob bo'lishi kerak
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Phone)
                .IsUnique();

            // Karta raqami noyob bo'lishi kerak
            modelBuilder.Entity<Card>()
                .HasIndex(c => c.Number)
                .IsUnique();
        }
    }
}
