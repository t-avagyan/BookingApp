using BookingApp.Domain.Entities;

namespace BookingApp.Application.Interfaces
{
    public interface IBusinessRepository
    {
        Task AddAsync(Business business);
        Task<Business?> GetByIdAsync(Guid id);
        Task<List<Business>> GetAllAsync();
    }
}
