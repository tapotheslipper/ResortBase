using System.ComponentModel.DataAnnotations;

namespace ResortBase.Models.View
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Введите адрес эл. почты")]
        [EmailAddress(ErrorMessage = "Некорректный адрес эл. почты")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Введите пароль")]
        public string Password { get; set; } = "";

        public string? ReturnUrl { get; set; }
    }
}