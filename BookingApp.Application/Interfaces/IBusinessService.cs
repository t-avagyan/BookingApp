using BookingApp.Application.DTOs.Businesses;

namespace BookingApp.Application.Interfaces
{
    public interface IBusinessService
    {
        Task<BusinessResponseDto> CreateAsync(CreateBusinessRequestDto dto);
        Task<BusinessResponseDto?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<BusinessResponseDto>> GetAllAsync();
    }
}
