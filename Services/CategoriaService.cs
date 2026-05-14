using GelebeApi.DTOs;
using GelebeApi.Models;
using GelebeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace GelebeApi.Services;

public interface ICategoriaService
{
    Task<List<CategoriaDto>> GetAllAsync();
    Task<CategoriaDto?> GetByIdAsync(int id);
    Task<CategoriaDto> CreateAsync(CategoriaCreateDto dto);
    Task<CategoriaDto?> UpdateAsync(int id, CategoriaUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}

public class CategoriaService : ICategoriaService
{
    private readonly GelebeDbContext _db;

    public CategoriaService(GelebeDbContext db) => _db = db;

    public async Task<List<CategoriaDto>> GetAllAsync()
    {
        return await _db.Categorias
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaDto(c.Id, c.Nombre))
            .ToListAsync();
    }

    public async Task<CategoriaDto?> GetByIdAsync(int id)
    {
        var c = await _db.Categorias.FindAsync(id);
        return c is null ? null : new CategoriaDto(c.Id, c.Nombre);
    }

    public async Task<CategoriaDto> CreateAsync(CategoriaCreateDto dto)
    {
        var cat = new Categoria { Nombre = dto.Nombre };
        _db.Categorias.Add(cat);
        await _db.SaveChangesAsync();
        return new CategoriaDto(cat.Id, cat.Nombre);
    }

    public async Task<CategoriaDto?> UpdateAsync(int id, CategoriaUpdateDto dto)
    {
        var cat = await _db.Categorias.FindAsync(id);
        if (cat is null) return null;

        cat.Nombre = dto.Nombre;
        await _db.SaveChangesAsync();
        return new CategoriaDto(cat.Id, cat.Nombre);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var cat = await _db.Categorias.FindAsync(id);
        if (cat is null) return false;

        // Verificar que no tenga productos asociados
        var hasProducts = await _db.Productos.AnyAsync(p => p.CategoriaId == id);
        if (hasProducts)
            throw new InvalidOperationException("No se puede eliminar una categoría con productos asociados.");

        _db.Categorias.Remove(cat);
        await _db.SaveChangesAsync();
        return true;
    }
}
