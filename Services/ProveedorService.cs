using GelebeApi.DTOs;
using GelebeApi.Models;
using GelebeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace GelebeApi.Services;

public interface IProveedorService
{
    Task<List<ProveedorDto>> GetAllAsync();
    Task<ProveedorDto?> GetByIdAsync(int id);
    Task<ProveedorDto> CreateAsync(ProveedorCreateDto dto);
    Task<ProveedorDto?> UpdateAsync(int id, ProveedorUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}

public class ProveedorService : IProveedorService
{
    private readonly GelebeDbContext _db;

    public ProveedorService(GelebeDbContext db) => _db = db;

    public async Task<List<ProveedorDto>> GetAllAsync()
    {
        return await _db.Proveedores
            .OrderBy(p => p.Nombre)
            .Select(p => new ProveedorDto(p.Id, p.Nombre, p.Contacto, p.Activo))
            .ToListAsync();
    }

    public async Task<ProveedorDto?> GetByIdAsync(int id)
    {
        var p = await _db.Proveedores.FindAsync(id);
        return p is null ? null : new ProveedorDto(p.Id, p.Nombre, p.Contacto, p.Activo);
    }

    public async Task<ProveedorDto> CreateAsync(ProveedorCreateDto dto)
    {
        var proveedor = new Proveedor
        {
            Nombre = dto.Nombre,
            Contacto = dto.Contacto,
            Activo = true
        };
        _db.Proveedores.Add(proveedor);
        await _db.SaveChangesAsync();
        return new ProveedorDto(proveedor.Id, proveedor.Nombre, proveedor.Contacto, proveedor.Activo);
    }

    public async Task<ProveedorDto?> UpdateAsync(int id, ProveedorUpdateDto dto)
    {
        var proveedor = await _db.Proveedores.FindAsync(id);
        if (proveedor is null) return null;

        proveedor.Nombre = dto.Nombre;
        proveedor.Contacto = dto.Contacto;
        proveedor.Activo = dto.Activo;

        await _db.SaveChangesAsync();
        return new ProveedorDto(proveedor.Id, proveedor.Nombre, proveedor.Contacto, proveedor.Activo);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var proveedor = await _db.Proveedores.FindAsync(id);
        if (proveedor is null) return false;

        proveedor.Activo = false;
        await _db.SaveChangesAsync();
        return true;
    }
}
