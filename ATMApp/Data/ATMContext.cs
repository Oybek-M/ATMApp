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


        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    // Zarur fluent API konfiguratsiyasi
        //}
    }
}
