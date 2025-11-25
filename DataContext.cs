using Microsoft.EntityFrameworkCore;
using SeniorCenterWebApp.Models;

namespace SeniorCenterWebApp.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
        

        public DbSet<User> Users { get; set; }
        public DbSet<TestResult> TestResults{ get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<UserActivities> UserActivities { get; set; }

        
        // Определяем, какой провайдер используется
        public bool IsNpgsql => Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL";

    }
}
