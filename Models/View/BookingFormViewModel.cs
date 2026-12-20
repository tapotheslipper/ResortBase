using System.ComponentModel.DataAnnotations;

namespace ResortBase.Models.View
{
    public class AccomodationOptionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class BookingFormViewModel
    {
        [Required(ErrorMessage = "Выберите вариант размещения")]
        public int AccomodationId { get; set; }

        [Required(ErrorMessage = "Выберите дату заезда")]
        public DateOnly? CheckIn { get; set; }

        [Required(ErrorMessage = "Выберите дату выезда")]
        public DateOnly? CheckOut { get; set; }

        [Required(ErrorMessage = "Выберите количество гостей")]
        [Range(1, 50, ErrorMessage = "Укажите количество гостей")]
        public int Guests { get; set; } = 1;

        public List<AccomodationOptionViewModel> Accomodations { get; set; } = new();
    }
}