using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SeniorCenterWebApp.Data;
using SeniorCenterWebApp.Services;


var builder = WebApplication.CreateBuilder(args);

// Регистрируем сервис для выбора подключения
builder.Services.AddSingleton<DatabaseConnectionService2>();

// Получаем строку подключения
var dbService = builder.Services.BuildServiceProvider().GetService<DatabaseConnectionService2>();
var connectionString = dbService?.GetConnectionString();

if (string.IsNullOrEmpty(connectionString))
{
    throw new Exception("Не удалось получить строку подключения.");
}

// Определяем провайдера по строке подключения
if (connectionString.Contains("Host=", StringComparison.OrdinalIgnoreCase))
{
    // Supabase (PostgreSQL)
    builder.Services.AddDbContext<DataContext>(options =>
        options.UseNpgsql(connectionString));
}
else
{
    // SQL Server
    builder.Services.AddDbContext<DataContext>(options =>
        options.UseSqlServer(connectionString));
}

builder.Services.AddRazorPages();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.Run();

//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.EntityFrameworkCore;
//using SeniorCenterWebApp.Data; 



//// Убедитесь, что пространство имен соответствует вашей структуре
//var builder = WebApplication.CreateBuilder(args);

//// Подключение DataContext к Supabase PostgreSQL
//builder.Services.AddDbContext<DataContext>(options =>
//    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddRazorPages();

//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//    .AddCookie(options =>
//    {
//        options.LoginPath = "/Account/Login";
//        options.AccessDeniedPath = "/Account/AccessDenied";
//    });

//builder.Services.AddAuthorization();

//var app = builder.Build();

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapRazorPages();
//app.Run();