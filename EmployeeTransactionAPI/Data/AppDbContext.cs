using EmployeeTransactionAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTransactionAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Employee)
                .WithMany(e => e.Transactions)
                .HasForeignKey(t => t.UserId);
        }
    }
}
