using BookingApp.Domain.Common;

namespace BookingApp.Domain.Entities
{
    public class Service : BaseEntity
    {
        public int BuisnessId { get; set; }
        public Business? Business { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = false;
    }
}
