using System.ComponentModel.DataAnnotations;

namespace GelebeApi.DTOs;

// ── Categoría ──
public record CategoriaDto(int Id, string Nombre);

public record CategoriaCreateDto([Required][MaxLength(100)] string Nombre);

public record CategoriaUpdateDto([Required][MaxLength(100)] string Nombre);
