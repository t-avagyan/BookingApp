using BookingApp.Application.DTOs.Businesses;
using BookingApp.Application.Interfaces;
using BookingApp.Domain.Entities;
using BookingApp.Domain.Exceptions;

namespace BookingApp.Application.Services
{
    public class BusinessService (IBusinessRepository businessRepository) :  IBusinessService
    {
        public async Task<BusinessResponseDto> CreateAsync(CreateBusinessRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new DomainException("Business name is required.");

            if (dto.Name.Length > 100)
                throw new DomainException("Business name cannot be longer than 100 characters.");

            if (!string.IsNullOrWhiteSpace(dto.Description) && dto.Description.Length > 1000)
                throw new DomainException("Business description cannot be longer than 1000 characters.");

            if (!TimeZoneInfo.TryFindSystemTimeZoneById(dto.TimeZoneId, out _))
                throw new DomainException("Invalid time zone.");
            
            var businessEntity = new Business
            {
                Name = dto.Name,
                Description = dto.Description,
                TimeZoneId = dto.TimeZoneId,
            };

            await businessRepository.AddAsync(businessEntity);

            var response = ToResponse(businessEntity);

            return response;
        }

        public async Task<BusinessResponseDto?> GetByIdAsync(Guid id)
        {
            var businessEntity = await businessRepository.GetByIdAsync(id);

            if (businessEntity is null)
                return null;

            var response = ToResponse(businessEntity);

            return response;
        }

        public async Task<IReadOnlyList<BusinessResponseDto>> GetAllAsync()
        {
            var result = await businessRepository.GetAllAsync();

            return result.Select(ToResponse).ToList();
        }

        private static BusinessResponseDto ToResponse(Business business)
        {
            var response = new BusinessResponseDto
            {
                Id = business.Id,
                Name = business.Name,
                Description = business.Description,
                TimeZoneId = business.TimeZoneId
            };

            return response;
        }
    }
}
