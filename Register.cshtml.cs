using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SeniorCenterWebApp.Data;
using SeniorCenterWebApp.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace SeniorCenterWebApp.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly DataContext _context;

        public RegisterModel(DataContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [StringLength(50, MinimumLength = 3)]
            public string Username { get; set; }

            [Required]
            [DataType(DataType.Password)]
            [StringLength(100, MinimumLength = 6)]
            public string Password { get; set; }

            [Required]
            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "Пароли не совпадают")]
            public string ConfirmPassword { get; set; }

            [EmailAddress]
            public string Email { get; set; }

            [StringLength(100)]
            public string FullName { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // Проверяем, есть ли уже такой Username
            var existingUser = await _context.Users
    .FirstOrDefaultAsync(u => u.Username == Input.Username);

            if (existingUser != null)
            {
                ModelState.AddModelError(string.Empty, "Пользователь с таким именем уже существует");
                return Page();
            }
            // Генерация соли
            var salt = GenerateSalt();
            // Хеширование пароля
            var hash = HashPassword(Input.Password, salt);

            var user = new Models.User
            {
                Username = Input.Username,
                PasswordHash = hash,
                Salt = salt,
                Email = Input.Email,
                FullName = Input.FullName,
                RegistrationDate = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // После регистрации можно перенаправить на страницу логина
            return RedirectToPage("/Account/Login");
        }

        private string GenerateSalt()
        {
            byte[] saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        private string HashPassword(string password, string salt)
        {
            using var sha256 = SHA256.Create();
            var combined = Encoding.UTF8.GetBytes(password + salt);
            var hash = sha256.ComputeHash(combined);
            return Convert.ToBase64String(hash);
        }
    }
}

















































//    //private readonly SeniorCenterDbContext _context;

//    //public RegisterModel(SeniorCenterDbContext context)
//    //{
//    //    _context = context;
//    //}

//    [BindProperty]
//    public InputModel Input { get; set; }

//    public class InputModel
//    {
//        [Required(ErrorMessage = "Имя пользователя обязательно.")]
//        [StringLength(50, ErrorMessage = "Имя пользователя не должно превышать 50 символов.")]
//        [Display(Name = "Имя пользователя")]
//        public string Username { get; set; }

//        [Required(ErrorMessage = "Пароль обязателен.")]
//        [DataType(DataType.Password)]
//        [Display(Name = "Пароль")]
//        public string Password { get; set; }

//        [DataType(DataType.Password)]
//        [Display(Name = "Подтверждение пароля")]
//        [Compare("Password", ErrorMessage = "Пароль и подтверждение пароля не совпадают.")]
//        public string ConfirmPassword { get; set; }

//        [DataType(DataType.EmailAddress)]
//        [Display(Name = "Email")]
//        public string Email { get; set; }

//        [Display(Name = "Полное имя")]
//        [StringLength(100, ErrorMessage = "Полное имя не должно превышать 100 символов.")]
//        public string FullName { get; set; }
//    }

//    //public async Task<IActionResult> OnPostAsync()
//    //{
//    //    if (!ModelState.IsValid)
//    //    {
//    //        return Page();
//    //    }

//    //    //  Проверяем, существует ли пользователь с таким именем уже
//    //    if (await _context.Users.AnyAsync(u => u.Username == Input.Username))
//    //    {
//    //        ModelState.AddModelError("Input.Username", "Имя пользователя уже занято.");
//    //        return Page();
//    //    }

//    //    //  Генерация "соли"
//    //    string salt = GenerateSalt();

//    //    //  Хэширование пароля с использованием соли
//    //    string passwordHash = HashPassword(Input.Password, salt);

//    //    var user = new User
//    //    {
//    //        Username = Input.Username,
//    //        PasswordHash = passwordHash,
//    //        Salt = salt,
//    //        Email = Input.Email,
//    //        FullName = Input.FullName,
//    //        RegistrationDate = DateTime.Now
//    //    };

//    //    _context.Users.Add(user);
//    //    await _context.SaveChangesAsync();

//    //    //  TODO: После успешной регистрации можно перенаправить пользователя на страницу авторизации/////ааааа

//    //    return RedirectToPage("/Account/CenterInfo"); //  Перенаправление на главную страницу //ПОМЕНЯТЬ
//    //}

//    //  Генерация случайной "соли"
//    private string GenerateSalt()
//    {
//        byte[] saltBytes = new byte[16];
//        using (var rng = RandomNumberGenerator.Create())
//        {
//            rng.GetBytes(saltBytes);
//        }
//        return Convert.ToBase64String(saltBytes);
//    }

//    //  Хэширование пароля с использованием SHA256
//    private string HashPassword(string password, string salt)
//    {
//        using (var sha256 = SHA256.Create())
//        {
//            string saltedPassword = password + salt;
//            byte[] passwordBytes = Encoding.UTF8.GetBytes(saltedPassword);
//            byte[] hashBytes = sha256.ComputeHash(passwordBytes);
//            return Convert.ToBase64String(hashBytes);
//        }
//    }
//}


