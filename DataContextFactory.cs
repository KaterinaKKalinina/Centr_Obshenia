using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace SeniorCenterWebApp.Data
{
    public class DataContextFactory : IDesignTimeDbContextFactory<DataContext>
    {
        public DataContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DataContext>();

            //// Строка подключения к Supabase PostgreSQL
            optionsBuilder.UseNpgsql(
                "Host=aws-1-eu-north-1.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.xpigsawjoyiavjcqlxck;Password=Ktgtcnjr111;;SslMode=Require;Trust Server Certificate=true"
            );





            // Здесь можно указать любую строку подключения для миграций
            // Например, локальный SQL Server
            var connectionString = "Host=aws-1-eu-north-1.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.xpigsawjoyiavjcqlxck;Password=Ktgtcnjr111;SslMode=Require;Trust Server Certificate=true";

            
            
            optionsBuilder.UseSqlServer(connectionString); // или UseNpgsql





            return new DataContext(optionsBuilder.Options);

            

           
        }
    }
}
