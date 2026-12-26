using BookingApp.Application.Interfaces;
using BookingApp.Domain.Entities;
using BookingApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Infrastructure.Repositories
{
    public class ServiceRepository(BookingDbContext context) : IServiceRepository
    {
        public async Task AddAsync(Service service)
        {
            await context.Services.AddAsync(service);

            await context.SaveChangesAsync();
        }

        public async Task<Service?> GetByIdAsync(Guid id, Guid businessId)
        {
            return await context.Services.FirstOrDefaultAsync(s => s.Id == id && s.BusinessId == businessId);
        }

        public async Task<List<Service>> GetByBusinessIdAsync(Guid businessId)
        {
            return await context.Services.AsNoTracking().Where(s => s.BusinessId == businessId).ToListAsync();
        }
    }
}
