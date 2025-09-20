using Microsoft.EntityFrameworkCore;
using API.Models;

namespace API.Data
{
    public class EquityDbContext : DbContext
    {
        public EquityDbContext(DbContextOptions<EquityDbContext> options) : base(options)
        {
        }
        
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Position> Positions { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure Transaction entity
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.TransactionId);
                entity.Property(e => e.TransactionId).ValueGeneratedOnAdd();
                entity.HasIndex(e => new { e.TradeId, e.Version }).IsUnique();
            });
            
            // Configure Position entity
            modelBuilder.Entity<Position>(entity =>
            {
                entity.ToTable("Position");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.HasIndex(e => e.SecurityCode).IsUnique();
            });
        }
    }
}