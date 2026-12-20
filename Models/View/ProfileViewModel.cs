using System.ComponentModel.DataAnnotations;

namespace ResortBase.Models.View
{
    public class ProfileDataViewModel
    {
        [Required(ErrorMessage = "Введите ФИО")]
        [StringLength(100)]
        public string FullName { get; set; } = "";

        [RegularExpression(@"^\+?[0-9\s\-\(\)]{10,18}$", ErrorMessage = "Некорректный телефон")]
        public string? Phone { get; set; }
    }

    public class ProfileBankViewModel
    {
        [StringLength(100)]
        public string? BankName { get; set; }

        [RegularExpression(@"^[0-9]{20}$", ErrorMessage = "Номер счёта - 20 циф")]
        public string? BankAccount { get; set; }
    }

    public class BookingHistoryItemViewModel
    {
        public string AccomodationName { get; set; } = "";
        public DateOnly CheckIn { get; set; }
        public DateOnly CheckOut { get; set; }
        public int Guests { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsUpcoming { get; set; }
    }
}