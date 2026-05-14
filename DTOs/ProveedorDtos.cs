using System.ComponentModel.DataAnnotations;

namespace GelebeApi.DTOs;

// ── Proveedor ──
public record ProveedorDto(int Id, string Nombre, string? Contacto, bool Activo);

public record ProveedorCreateDto(
    [Required][MaxLength(200)] string Nombre,
    [MaxLength(200)] string? Contacto
);

public record ProveedorUpdateDto(
    [Required][MaxLength(200)] string Nombre,
    [MaxLength(200)] string? Contacto,
    bool Activo
);
