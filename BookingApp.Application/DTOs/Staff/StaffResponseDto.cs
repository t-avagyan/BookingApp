using System.Diagnostics.Contracts;

namespace BookingApp.Application.DTOs.Staff
{
    public class StaffResponseDto
    {
        public Guid Id { get; set; }
        public Guid BusinessId { get; set; }
        public string FullName { get; set; } = string.Empty;
    }
}
