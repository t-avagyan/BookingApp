using BookingApp.Domain.Common;

namespace BookingApp.Domain.Entities
{
    public class Staff : BaseEntity
    {
        public int BusinessId { get; set; }
        public Business? Busiinnes { get; set; }
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = false;
        public required List<WorkingHours> WorkingHours { get; set; }
        public required List<Booking> Bookings { get; set; }
    }
}
