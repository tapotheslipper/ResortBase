using ResortBase.Models.Entities;
using ResortBase.Queries;
using ResortBase.Models.View;

namespace ResortBase.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingQueries _bookings;
        private readonly IAccomodationQueries _accomodations;

        public BookingService(IBookingQueries bookings, IAccomodationQueries accomodations)
        {
            _bookings = bookings;
            _accomodations = accomodations;
        }

        public async Task<BookingFormViewModel> GetFormAsync(int? accomodationId)
        {
            var form = new BookingFormViewModel { AccomodationId = accomodationId ?? 0 };
            await FillOptionsAsync(form);
            if (form.AccomodationId == 0 && form.Accomodations.Count > 0)
            {
                form.AccomodationId = form.Accomodations[0].Id;
            }
            return form;
        }

        public async Task FillOptionsAsync(BookingFormViewModel form)
        {
            var items = await _accomodations.GetAllAsync();
            form.Accomodations = items.Select(a => new AccomodationOptionViewModel { Id = a.Id, Name = a.Name }).ToList();
        }

        public async Task<List<string>> GetBusyDatesAsync(int accomodationId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var bookings = await _bookings.GetActiveByAccomodationAsync(accomodationId, today);

            var result = new List<string>();
            foreach (var b in bookings)
            {
                for (var d = b.CheckIn; d < b.CheckOut; d = d.AddDays(1))
                {
                    result.Add(d.ToString("yyyy-MM-dd"));
                }
            }
            return result;
        }

        public async Task<string?> CreateAsync(int userId, BookingFormViewModel form)
        {
            var checkIn = form.CheckIn!.Value;
            var checkOut = form.CheckOut!.Value;

            if (checkIn < DateOnly.FromDateTime(DateTime.Today)) return "Дата заезда не может быть в прошлом";
            if (checkOut < checkIn) return "Дата выезда не может быть позже даты заезда";

            var accomodation = await _accomodations.GetByIdAsync(form.AccomodationId);
            if (accomodation == null) return "Вариант размещения не найден";
            if (form.Guests > accomodation.Capacity || form.Guests < 1) return $"Максимальная вместимость = {accomodation.Capacity} чел, минимальная - 1";
            if (await _bookings.HasOverlapAsync(accomodation.Id, checkIn, checkOut)) return "Выбранные даты уже заняты";

            var nights = checkOut.DayNumber - checkIn.DayNumber;
            await _bookings.AddAsync(new Booking
            {
                UserId = userId,
                AccomodationId = accomodation.Id,
                CheckIn = checkIn,
                CheckOut = checkOut,
                Guests = form.Guests,
                TotalPrice = nights * accomodation.Price
            });
            return null;
        }
    }
}