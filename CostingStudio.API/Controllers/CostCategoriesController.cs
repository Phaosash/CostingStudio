using CostingStudio.Application.Contracts;
using CostingStudio.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CostingStudio.API.Controllers;

[ApiController]
[Route("api/cost-categories")]
public class CostCategoriesController(CostCategoryService service) : ControllerBase {
    private readonly CostCategoryService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll (CancellationToken cancellationToken){
        var result = await _service.GetAllAsync(cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create (CreateCostCategoryRequest request, CancellationToken cancellationToken){
        try {
            var result = await _service.CreateAsync(request, cancellationToken);

            return Created($"/api/cost-categories/{result.Id}", result);
        } catch (ArgumentException ex){
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update (Guid id, UpdateCostCategoryRequest request, CancellationToken cancellationToken){
        try {
            var result = await _service.UpdateAsync(id, request, cancellationToken);

            return result is null ? NotFound() : Ok(result);
        } catch (ArgumentException ex){
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deactivate (Guid id, CancellationToken cancellationToken){
        var success = await _service.DeactivateAsync(id, cancellationToken);

        return success ? NoContent() : NotFound();
    }
}