using System.ComponentModel.DataAnnotations;

namespace EduHome.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Введите ваше полное имя")]
        [StringLength(100)]
        public string FullName { get; set; } 
        [Required(ErrorMessage = "Введите Email"), EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Введите пароль"), DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Подтвердите пароль")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Пароли не совпадают")]
        public string ConfirmPassword { get; set; }
    }
}