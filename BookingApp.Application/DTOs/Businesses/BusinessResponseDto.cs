namespace BookingApp.Application.DTOs.Businesses
{
    public class BusinessResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string TimeZoneId { get; set; } = string.Empty;
    }
}
