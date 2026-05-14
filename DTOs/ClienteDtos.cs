using System.ComponentModel.DataAnnotations;

namespace GelebeApi.DTOs;

// ── Cliente ──
public record ClienteDto(int Id, string Nombre, string? Telefono, string? Email, string? Direccion, bool Activo);

public record ClienteCreateDto(
    [Required][MaxLength(200)] string Nombre,
    [MaxLength(50)] string? Telefono,
    [MaxLength(200)] string? Email,
    [MaxLength(500)] string? Direccion
);

public record ClienteUpdateDto(
    [Required][MaxLength(200)] string Nombre,
    [MaxLength(50)] string? Telefono,
    [MaxLength(200)] string? Email,
    [MaxLength(500)] string? Direccion,
    bool Activo
);
