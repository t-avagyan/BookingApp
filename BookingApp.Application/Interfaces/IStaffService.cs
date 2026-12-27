using BookingApp.Application.DTOs.Staff;
using BookingApp.Domain.Entities;

namespace BookingApp.Application.Interfaces
{
    public interface IStaffService
    {
        Task<StaffResponseDto?> CreateAsync(Guid businessId, CreateStaffRequestDto dto);
        Task<StaffResponseDto?> GetByIdAsync(Guid id, Guid businessId);
        Task<IReadOnlyList<StaffResponseDto>?> GetByBusinessIdAsync(Guid businessId);
        Task<bool> AssignServiceAsync(Guid businessId, Guid staffId, Guid serviceiD);
        
    }
}
