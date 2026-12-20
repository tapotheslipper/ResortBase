using System.ComponentModel.DataAnnotations;

namespace ResortBase.Models.View
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Введите ФИО")]
        [StringLength(100)]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Введите адрес эл. почты")]
        [EmailAddress(ErrorMessage = "Некорректный адрес эл. почты")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Введите пароль")]
        [MinLength(6, ErrorMessage = "Пароль - минимум 6 символов")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Введите подтверждение пароля")]
        [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
        public string ConfirmPassword { get; set; } = "";
    }
}