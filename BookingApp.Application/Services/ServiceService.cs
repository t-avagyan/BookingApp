using BookingApp.Application.DTOs.Services;
using BookingApp.Application.Interfaces;
using BookingApp.Domain.Entities;
using BookingApp.Domain.Exceptions;

namespace BookingApp.Application.Services
{
    public class ServiceService(IServiceRepository serviceRepository, IBusinessRepository businessRepository) : IServiceService
    {
        public async Task<ServiceResponseDto?> CreateAsync(Guid businessId, CreateServiceRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new DomainException("Service name is required.");

            if (dto.Name.Length > 200)
                throw new DomainException("Service name cannot be longer than 200 characters.");

            if (dto.DurationMinutes <= 0)
                throw new DomainException("Service duration must be greater than zero.");

            if (dto.Price < 0)
                throw new DomainException("Service price cannot be negative.");

            var business = await businessRepository.GetByIdAsync(businessId);

            if (business is null)
                return null;

            var serviceEntity = new Service
            {
                BusinessId = businessId,
                Name = dto.Name,
                DurationMinutes = dto.DurationMinutes,
                Price = dto.Price,
                IsActive = true
            };

            await serviceRepository.AddAsync(serviceEntity);

            return ToResponse(serviceEntity);
        }

        public async Task<ServiceResponseDto?> GetByIdAsync(Guid id, Guid businessId)
        {
            var serviceEntity = await serviceRepository.GetByIdAsync(id, businessId);

            if (serviceEntity is null)
                return null;

            return ToResponse(serviceEntity);
        }

        public async Task<IReadOnlyList<ServiceResponseDto>?> GetByBusinessIdAsync(Guid businessId)
        {
            var business = await businessRepository.GetByIdAsync(businessId);

            if (business is null)
                return null; 

            var response = await serviceRepository.GetByBusinessIdAsync(businessId);

            return response.Select(ToResponse).ToList();
        }

        private static ServiceResponseDto ToResponse(Service service)
        {
            var response = new ServiceResponseDto
            {
                Id = service.Id,
                BusinessId = service.BusinessId,
                Name = service.Name,
                DurationMinutes = service.DurationMinutes,
                Price = service.Price
            };

            return response;
        }
        
    }
}
