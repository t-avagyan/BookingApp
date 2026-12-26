using BookingApp.Application.DTOs.Staff;

namespace BookingApp.Application.Interfaces
{
    public interface IStaffService
    {
        Task<StaffResponseDto?> CreateAsync(Guid businessId, CreateStaffRequestDto dto);
        Task<StaffResponseDto?> GetByIdAsync(Guid id, Guid businessId);
        Task<IReadOnlyList<StaffResponseDto>?> GetByBusinessIdAsync(Guid businessId);
    }
}
