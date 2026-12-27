using BookingApp.Domain.Entities;

namespace BookingApp.Application.Interfaces
{
    public interface IStaffRepository
    {
        Task AddAsync(Staff staff);
        Task<Staff?> GetByIdAsync(Guid id, Guid businessId);
        Task<List<Staff>> GetByBusinessIdAsync(Guid businessId);
        Task<Staff?> GetByIdWithServicesAsync(Guid staffId, Guid bsuinessId);
        Task SaveChangesAsync();
    }
}
