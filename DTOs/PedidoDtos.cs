using System.ComponentModel.DataAnnotations;
using GelebeApi.Models;

namespace GelebeApi.DTOs;

// ── Pedido ──
public record PedidoDto(
    int Id,
    DateTime Fecha,
    string Estado,
    string? Notas,
    int ClienteId,
    string ClienteNombre,
    List<ItemPedidoDto> Items
);

public record PedidoResumenDto(
    int Id,
    DateTime Fecha,
    string Estado,
    int ClienteId,
    string ClienteNombre,
    int CantidadItems,
    decimal Total
);

public record PedidoCreateDto(
    [Required] int ClienteId,
    DateTime? Fecha,
    string? Notas,
    [Required][MinLength(1)] List<ItemPedidoCreateDto> Items
);

public record PedidoUpdateDto(
    string? Notas,
    List<ItemPedidoCreateDto>? Items
);

public record CambioEstadoDto([Required] string Estado);

// ── ItemPedido ──
public record ItemPedidoDto(int Id, int Cantidad, decimal PrecioUnitario, int ProductoId, string ProductoDescripcion);

public record ItemPedidoCreateDto(
    [Required] int ProductoId,
    [Required][Range(1, int.MaxValue)] int Cantidad,
    decimal? PrecioUnitario
);
