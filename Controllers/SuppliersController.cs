using InventoryManagementAPI.DTOs;
using InventoryManagementAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SuppliersController(ISupplierService suppliers) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SupplierResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SupplierResponse>>> GetAll() =>
        Ok(await suppliers.GetAllAsync());

    [HttpGet("{id:int}")]
    [ProducesResponseType<SupplierResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SupplierResponse>> GetById(int id) =>
        Ok(await suppliers.GetByIdAsync(id));

    [HttpPost]
    [ProducesResponseType<SupplierResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<SupplierResponse>> Create(SupplierRequest request)
    {
        var supplier = await suppliers.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = supplier.Id }, supplier);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<SupplierResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<SupplierResponse>> Update(int id, SupplierRequest request) =>
        Ok(await suppliers.UpdateAsync(id, request));

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await suppliers.DeleteAsync(id);
        return NoContent();
    }
}
