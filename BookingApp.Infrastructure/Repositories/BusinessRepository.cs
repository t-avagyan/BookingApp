using BookingApp.Application.Interfaces;
using BookingApp.Domain.Entities;
using BookingApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Infrastructure.Repositories
{
    public class BusinessRepository(BookingDbContext context) : IBusinessRepository
    {
        public async Task AddAsync(Business business)
        {
            await context.Businesses.AddAsync(business);

            await context.SaveChangesAsync();
        }
        
        public async Task<Business?> GetByIdAsync(Guid id)
        {
            return await context.Businesses.FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Business>> GetAllAsync()
        {
            return await context.Businesses.AsNoTracking().ToListAsync();
        }
    }
}
