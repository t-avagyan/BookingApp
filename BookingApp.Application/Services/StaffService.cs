using BookingApp.Application.DTOs.Staff;
using BookingApp.Application.Interfaces;
using BookingApp.Domain.Entities;
using BookingApp.Domain.Exceptions;
using System.Reflection.Metadata.Ecma335;

namespace BookingApp.Application.Services
{
    public class StaffService(IStaffRepository staffRepository, IBusinessRepository businessRepository, IServiceRepository serviceRepository) : IStaffService
    {
        public async Task<StaffResponseDto?> CreateAsync(Guid businessId, CreateStaffRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
                throw new DomainException("Staff member name is required.");

            if (dto.FullName.Length > 200)
                throw new DomainException("Staff member name cannot be longer than 200 characters.");
                    
            var business = await businessRepository.GetByIdAsync(businessId);

            if (business is null)
                return null;

            var staffEntity = new Staff
            {
                BusinessId = businessId,
                FullName = dto.FullName,
                IsActive = true
            };

            await staffRepository.AddAsync(staffEntity);

            return ToResponse(staffEntity);
        }

        public async Task<StaffResponseDto?> GetByIdAsync(Guid id, Guid businessId)
        {
            var staffEntity = await staffRepository.GetByIdAsync(id, businessId);

            if(staffEntity is null)
                return null;

            return ToResponse(staffEntity);
        }

        public async Task<IReadOnlyList<StaffResponseDto>?> GetByBusinessIdAsync(Guid businessId)
        {
            var business = await businessRepository.GetByIdAsync(businessId);

            if (business is null)
                return null;

            var response = await staffRepository.GetByBusinessIdAsync(businessId);

            return response.Select(ToResponse).ToList();
        }

        public async Task<bool> AssignServiceAsync(Guid businessId, Guid staffId, Guid serviceId)
        {
            var staff = await staffRepository.GetByIdWithServicesAsync(staffId, businessId);

            if (staff is null)
                return false;

            var service = await serviceRepository.GetByIdAsync(serviceId, businessId);

            if (service is null)
                return false;

            if (!staff.Services.Contains(service))
                staff.Services.Add(service);

            await staffRepository.SaveChangesAsync();
            
            return true;
        }

        private static StaffResponseDto ToResponse(Staff staff)
        {
            var response = new StaffResponseDto
            {
                Id = staff.Id,
                BusinessId = staff.BusinessId,
                FullName = staff.FullName
            };

            return response;
        }
    }
}
