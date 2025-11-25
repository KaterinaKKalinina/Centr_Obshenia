using SeniorCenterWebApp.Pages.Account;
using System;
using System.ComponentModel.DataAnnotations;

namespace SeniorCenterWebApp.Models
{
    public class User
    {
        public int Id { get; set; }
        //public string Id { get; set; } // поменяли с int на string

        [Required(ErrorMessage = "Имя пользователя обязательно.")]
        [StringLength(50, ErrorMessage = "Имя пользователя не должно превышать 50 символов.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Пароль обязателен.")]
        [DataType(DataType.Password)] //  Указывает, что это поле для пароля
        public string PasswordHash { get; set; } //  Храним *хэш* пароля, а не сам пароль

        public string Salt { get; set; } // "Соль" для повышения безопасности

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Display(Name = "Полное имя")]
        [StringLength(100, ErrorMessage = "Полное имя не должно превышать 100 символов.")]
        public string FullName { get; set; }

        [Display(Name = "Дата регистрации")]
        public DateTime? RegistrationDate { get; set; }





    }
}
