using System.ComponentModel.DataAnnotations;

namespace ResortBase.Models.View
{
    public class CallbackFormViewModel
    {
        [Required(ErrorMessage = "Введите имя")]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Введите телефон")]
        [RegularExpression(@"^\+?[0-9\s\-\(\)]{10,18}$", ErrorMessage = "Некорректный телефон")]
        public string Phone { get; set; } = "";

        [StringLength(500)]
        public string? Comment { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Необходимо согласие на обработку данных")]
        public bool Consent { get; set; }
    }
}