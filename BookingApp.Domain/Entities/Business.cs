using BookingApp.Domain.Common;

namespace BookingApp.Domain.Entities
{
    public class Business : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string TimeZoneId { get; set; } = string.Empty;
        public required List<Service> Services { get; set; }
        public required List<Staff> Staff { get; set; }

    }
}
