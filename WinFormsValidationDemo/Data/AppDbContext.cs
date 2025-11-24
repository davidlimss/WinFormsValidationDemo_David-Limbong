using Microsoft.EntityFrameworkCore;
using WinFormsValidationDemo.Models;
using WinFormsValidationDemo.Config;

namespace WinFormsValidationDemo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(
                    AppConfig.ConnectionString,
                    ServerVersion.AutoDetect(AppConfig.ConnectionString));
            }
        }
    }
}