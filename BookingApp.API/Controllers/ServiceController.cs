using BookingApp.Application.DTOs.Services;
using BookingApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.API.Controllers
{
    [ApiController]
    [Route("api/businesses/{businessId:guid}/services")]
    public class ServiceController(IServiceService service) : ControllerBase
    {
        [HttpGet("{id:guid}")]
        [ActionName(nameof(GetByIdAsync))]
        public async Task<ActionResult<ServiceResponseDto>> GetByIdAsync(Guid id, Guid businessId)
        {
            var result = await service.GetByIdAsync(id, businessId);

            if (result is null || result.BusinessId != businessId)
                return NotFound($"Service with id {id} does not exist.");

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(Guid businessId, CreateServiceRequestDto dto)
        {
            var result = await service.CreateAsync(businessId, dto);

            if (result is null)
                return NotFound($"Business with id {businessId} was not found.");

            return CreatedAtAction(nameof(GetByIdAsync), new { businessId, id = result.Id }, result);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ServiceResponseDto>>> GetByBusinessIdAsync(Guid businessId)
        {
            var result = await service.GetByBusinessIdAsync(businessId);

            if (result is null)
                return NotFound($"Business with id {businessId} was not found.");

            return Ok(result);
        }
    }
}
