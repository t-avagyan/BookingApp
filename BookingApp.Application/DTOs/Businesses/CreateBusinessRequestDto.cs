using BookingApp.Domain.Entities;

namespace BookingApp.Application.DTOs.Businesses
{
    public class CreateBusinessRequestDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string TimeZoneId { get; set; } = string.Empty;
    }
}
