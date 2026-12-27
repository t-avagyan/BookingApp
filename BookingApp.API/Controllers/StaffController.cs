using BookingApp.Application.DTOs.Staff;
using BookingApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.API.Controllers
{
    [ApiController]
    [Route("api/businesses/{businessId:guid}/staff")]
    public class StaffController(IStaffService service) : ControllerBase
    {
        [HttpGet("{id:guid}")]
        [ActionName(nameof(GetByIdAsync))]
        public async Task<ActionResult<StaffResponseDto>> GetByIdAsync(Guid id, Guid businessId)
        {
            var result = await service.GetByIdAsync(id, businessId);

            if (result is null)
                return NotFound($"Staff member with id {id} was not found.");

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<StaffResponseDto>>> GetByBusinessIdAsync(Guid businessId)
        {
            var result = await service.GetByBusinessIdAsync(businessId);

            if (result is null)
                return NotFound($"Business with id {businessId} was not found.");

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> CreateAsync(Guid businessId, CreateStaffRequestDto dto)
        {
            var result = await service.CreateAsync(businessId, dto);

            if (result is null)
                return NotFound($"Business with id {businessId} was not found.");

            return CreatedAtAction(nameof(GetByIdAsync), new { businessId, id = result.Id }, result);
        }

        [HttpPost("{staffId}/services/{serviceId}")]
        public async Task<IActionResult> AssignServiceToStaffMember(Guid businessId, Guid staffId, Guid serviceId)
        {
            var result = await service.AssignServiceAsync(businessId, staffId, serviceId);

            if(!result)
                return NotFound();

            return NoContent();
        }
    }
}
