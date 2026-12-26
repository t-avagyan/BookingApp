using BookingApp.Domain.Entities;

namespace BookingApp.Application.Interfaces
{
    public interface IServiceRepository
    {
        Task AddAsync(Service service);
        Task<Service?> GetByIdAsync(Guid id, Guid businessId);
        Task<List<Service>> GetByBusinessIdAsync(Guid businessId);
    }
}
