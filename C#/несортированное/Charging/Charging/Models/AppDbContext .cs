using Charging.Models;
using Microsoft.EntityFrameworkCore;

namespace Charging.Database
{
    public class AppDbContext : DbContext
    {
        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=charging.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", Password = "admin123", Role = "Admin" }
            );

            modelBuilder.Entity<Equipment>().HasData(
                new Equipment
                {
                    Id = 1,
                    Category = "Компьютерная",
                    Name = "Электронная книга",
                    LastChargeDate = System.DateTime.Now,
                    NextChargeDate = System.DateTime.Now.AddDays(30),
                    Status = "Active"
                }
            );
        }
    }
}