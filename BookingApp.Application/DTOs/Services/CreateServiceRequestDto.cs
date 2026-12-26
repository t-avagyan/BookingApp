namespace BookingApp.Application.DTOs.Services
{
    public class CreateServiceRequestDto
    {
        public string Name { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
      
    }
}
