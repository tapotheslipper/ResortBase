using System.ComponentModel.DataAnnotations;

namespace ResortBase.Models.View
{
    public class SubscribeFormViewModel
    {
        [Required(ErrorMessage = "Введите адрес эл. почты")]
        [EmailAddress(ErrorMessage = "Некорректный адрес эл. почты")]
        public string Email { get; set; }= "";

        [Range(typeof(bool), "true", "true", ErrorMessage = "Необходимо согласие на обработку данных")]
        public bool PersonalDataConsent { get; set; }

        public bool AdsConsent { get; set; }
    }
}