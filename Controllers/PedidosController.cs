using GelebeApi.DTOs;
using GelebeApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GelebeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _service;

    public PedidosController(IPedidoService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<PedidoResumenDto>>> GetAll(
        [FromQuery] DateTime? fechaDesde,
        [FromQuery] DateTime? fechaHasta,
        [FromQuery] int? clienteId,
        [FromQuery] string? estado)
    {
        var result = await _service.GetAllAsync(fechaDesde, fechaHasta, clienteId, estado);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PedidoDto>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result is null) return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// Retorna pedidos en estado Pendiente o EnArmado para la vista de armado.
    /// </summary>
    [HttpGet("armado")]
    public async Task<ActionResult<List<PedidoDto>>> GetPendientesArmado()
    {
        var result = await _service.GetPendientesArmadoAsync();
        return Ok(result);
    }

    /// <summary>
    /// Historial de pedidos de un cliente específico.
    /// </summary>
    [HttpGet("cliente/{clienteId}")]
    public async Task<ActionResult<List<PedidoResumenDto>>> GetByCliente(int clienteId)
    {
        var result = await _service.GetByClienteAsync(clienteId);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<PedidoDto>> Create([FromBody] PedidoCreateDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PedidoDto>> Update(int id, [FromBody] PedidoUpdateDto dto)
    {
        try
        {
            var result = await _service.UpdateAsync(id, dto);
            if (result is null) return NotFound();
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Cambiar el estado de un pedido (Pendiente → EnArmado → Armado → Facturado).
    /// </summary>
    [HttpPut("{id}/estado")]
    public async Task<ActionResult<PedidoDto>> CambiarEstado(int id, [FromBody] CambioEstadoDto dto)
    {
        try
        {
            var result = await _service.CambiarEstadoAsync(id, dto.Estado);
            if (result is null) return NotFound();
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Obtener/actualizar items de un pedido específico.
    /// </summary>
    [HttpGet("{id}/items")]
    public async Task<ActionResult> GetItems(int id)
    {
        var pedido = await _service.GetByIdAsync(id);
        if (pedido is null) return NotFound();
        return Ok(pedido.Items);
    }

    [HttpPut("{id}/items")]
    public async Task<ActionResult<PedidoDto>> UpdateItems(int id, [FromBody] List<ItemPedidoCreateDto> items)
    {
        try
        {
            var dto = new PedidoUpdateDto(null, items);
            var result = await _service.UpdateAsync(id, dto);
            if (result is null) return NotFound();
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
