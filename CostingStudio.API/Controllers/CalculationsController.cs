using CostingStudio.Application.Contracts;
using CostingStudio.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CostingStudio.API.Controllers;

[ApiController]
[Route("api/calculations")]
public class CalculationsController(ICostingService costingService) : ControllerBase {
    private readonly ICostingService _costingService = costingService;

    [HttpPost]
    [ProducesResponseType(typeof(CostingResponse), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Calculate ([FromBody] CalculateCostingRequest request, CancellationToken cancellationToken){
        try {
            var result = await _costingService.CalculateAsync(request, cancellationToken);

            return Ok(result);
        } catch (ArgumentException ex){
            return BadRequest(new { message = ex.Message });
        }
    }
}