using BookingApp.Domain.Common;

namespace BookingApp.Domain.Entities
{
    public class Staff : BaseEntity
    {
        public Guid BusinessId { get; set; }
        public Business? Business { get; set; }
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = false;
        public List<WorkingHours> WorkingHours { get; set; } = [];
        public List<Booking> Bookings { get; set; } = [];
        public List<Service> Services { get; set; } = [];

    }
}
