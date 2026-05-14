using System.ComponentModel.DataAnnotations;

namespace GelebeApi.DTOs;

// ── Producto ──
public record ProductoDto(
    int Id,
    string Descripcion,
    string? Codigo,
    decimal PrecioUnitario,
    string UnidadVenta,
    int CantidadPorEnvase,
    bool Activo,
    int ProveedorId,
    string ProveedorNombre,
    int CategoriaId,
    string CategoriaNombre
);

public record ProductoCreateDto(
    [Required][MaxLength(500)] string Descripcion,
    [MaxLength(50)] string? Codigo,
    [Required][Range(0, double.MaxValue)] decimal PrecioUnitario,
    [MaxLength(50)] string UnidadVenta,
    int CantidadPorEnvase,
    [Required] int ProveedorId,
    [Required] int CategoriaId
);

public record ProductoUpdateDto(
    [Required][MaxLength(500)] string Descripcion,
    [MaxLength(50)] string? Codigo,
    [Required][Range(0, double.MaxValue)] decimal PrecioUnitario,
    [MaxLength(50)] string UnidadVenta,
    int CantidadPorEnvase,
    bool Activo,
    [Required] int ProveedorId,
    [Required] int CategoriaId
);

public record ProductoBusquedaDto(int Id, string Descripcion, decimal PrecioUnitario, string UnidadVenta, int CantidadPorEnvase, string ProveedorNombre);

// Actualización masiva de precios
public record ActualizacionMasivaPreciosDto(
    [Required][Range(-100, 10000)] decimal Porcentaje,
    int? ProveedorId,
    int? CategoriaId
);
