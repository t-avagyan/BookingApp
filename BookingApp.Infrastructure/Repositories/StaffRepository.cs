using BookingApp.Application.Interfaces;
using BookingApp.Domain.Entities;
using BookingApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Infrastructure.Repositories
{
    public class StaffRepository(BookingDbContext context) : IStaffRepository
    { 
        public async Task AddAsync(Staff staff)
        {
            await context.StaffMembers.AddAsync(staff);

            await context.SaveChangesAsync();
        }

        public async Task<Staff?> GetByIdAsync(Guid id, Guid businessId)
        {
            return await context.StaffMembers.FirstOrDefaultAsync(s => s.Id == id && s.BusinessId == businessId);
        }

        public async Task<List<Staff>> GetByBusinessIdAsync(Guid businessID)
        {
            return await context.StaffMembers.AsNoTracking().Where(s => s.BusinessId == businessID).ToListAsync();
        }

        public async Task<Staff?> GetByIdWithServicesAsync(Guid staffId, Guid businessId)
        {
            var staff = await context.StaffMembers.Include(s => s.Services).FirstOrDefaultAsync(s => s.Id == staffId && s.BusinessId == businessId);

            return staff;
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
