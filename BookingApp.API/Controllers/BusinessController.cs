using BookingApp.Application.DTOs.Businesses;
using BookingApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.API.Controllers
{
    [ApiController]
    [Route("api/businesses")]
    public class BusinessController (IBusinessService service): ControllerBase
    {
        [HttpGet("{id:guid}")]
        [ActionName(nameof(GetByIdAsync))]
        public async Task<ActionResult<BusinessResponseDto>> GetByIdAsync(Guid id)
        {
            var result = await service.GetByIdAsync(id);

            if (result is null)
                return NotFound($"Business with id {id} does not exist.");

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<BusinessResponseDto>>> GetAllAsync()
        {
            var result = await service.GetAllAsync();
            
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateBusinessRequestDto dto)
        {
            var result = await service.CreateAsync(dto);

            return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Id }, result);
        }

        
    }
}
