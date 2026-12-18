namespace ResortBase.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string FullName { get; set; } = "";
        public string? Phone { get; set; }
        public DateOnly? BirthDate { get; set; }
        public string? BankName { get; set; }
        public string? BankAccount { get; set; }
        public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

        public List<Booking> Bookings { get; set; } = new();
    }
}