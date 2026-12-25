using BookingApp.Domain.Common;

namespace BookingApp.Domain.Entities
{
    public class Business : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string TimeZoneId { get; set; } = string.Empty;
        public List<Service> Services { get; set; } = [];
        public List<Staff> StaffMembers { get; set; } = [];
    }
}
