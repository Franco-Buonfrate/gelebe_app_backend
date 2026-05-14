using GelebeApi.DTOs;
using GelebeApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GelebeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;

    public ProductosController(IProductoService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<ProductoDto>>> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductoDto>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result is null) return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// Buscar productos por texto parcial (descripción, código o proveedor).
    /// Usado para autocompletado en la carga de pedidos.
    /// </summary>
    [HttpGet("buscar")]
    public async Task<ActionResult<List<ProductoBusquedaDto>>> Buscar([FromQuery] string q)
    {
        var result = await _service.BuscarAsync(q);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ProductoDto>> Create([FromBody] ProductoCreateDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProductoDto>> Update(int id, [FromBody] ProductoUpdateDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    /// <summary>
    /// Actualización masiva de precios por porcentaje,
    /// filtrable por proveedor y/o categoría.
    /// </summary>
    [HttpPost("actualizar-precios")]
    public async Task<ActionResult> ActualizarPrecios([FromBody] ActualizacionMasivaPreciosDto dto)
    {
        var count = await _service.ActualizarPreciosMasivamenteAsync(dto);
        return Ok(new { productosActualizados = count });
    }
}
