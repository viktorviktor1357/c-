using Charging.Database;
using Charging.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity;
using System.Windows;

namespace Charging
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Для EF Core 3.1 в .NET Framework
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated(); // Вместо Migrate() для простоты

                if (!db.Users.Any())
                {
                    db.Users.Add(new User
                    {
                        Username = "admin",
                        Password = "admin123",
                        Role = "Admin"
                    });
                    db.SaveChanges();
                }
            }
        }
    }
}