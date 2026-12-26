using BookingApp.Domain.Common;
using BookingApp.Domain.Enums;

namespace BookingApp.Domain.Entities
{
    public class Booking : BaseEntity
    {
        public Guid ServiceId { get; set; }
        public Service? Service { get; set; }
        public Guid StaffId { get; set; }
        public Staff? Staff { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public DateTime StartUtc { get; set; }
        public DateTime EndUtc { get; set; }
        public DateTime? CancelledAtUtc { get; set; }
        public BookingStatus Status { get; set; }
    }
}
