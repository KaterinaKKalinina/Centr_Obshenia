using Microsoft.EntityFrameworkCore;
using SeniorCenterWebApp.Models;


namespace SeniorCenterWebApp.Data
{
    //public class SeniorCenterDbContext : DbContext
    //{
    //    public SeniorCenterDbContext(DbContextOptions<SeniorCenterDbContext> options) : base(options)
    //    {
    //    }

    //    public DbSet<User> Users { get; set; } //  Свойство DbSet для таблицы Users
    //                                           // Добавьте таблицы для районов и мероприятий

    //    public DbSet<Activity> Activities { get; set; }
    //    //public DbSet<UserActivity> UserActivities { get; set; }


    //    protected override void OnModelCreating(ModelBuilder modelBuilder)
    //    {
    //        //  Конфигурация модели (например, указание уникального индекса для Username)
    //        modelBuilder.Entity<User>()
    //            .HasIndex(u => u.Username)
    //            .IsUnique();






    //        //  Дополнительные конфигурации модели здесь, если необходимо.
    //        base.OnModelCreating(modelBuilder);




    //    }








    //}
}
