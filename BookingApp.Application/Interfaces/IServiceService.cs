using BookingApp.Application.DTOs.Services;

namespace BookingApp.Application.Interfaces
{
    public interface IServiceService
    {
        Task<ServiceResponseDto?> CreateAsync(Guid businessId, CreateServiceRequestDto dto);
        Task<ServiceResponseDto?> GetByIdAsync(Guid id, Guid businessId);
        Task<IReadOnlyList<ServiceResponseDto>?> GetByBusinessIdAsync(Guid businessId); 
    }
}
