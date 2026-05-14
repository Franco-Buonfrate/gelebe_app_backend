using GelebeApi.DTOs;
using GelebeApi.Models;
using GelebeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace GelebeApi.Services;

public interface IClienteService
{
    Task<List<ClienteDto>> GetAllAsync();
    Task<ClienteDto?> GetByIdAsync(int id);
    Task<ClienteDto> CreateAsync(ClienteCreateDto dto);
    Task<ClienteDto?> UpdateAsync(int id, ClienteUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}

public class ClienteService : IClienteService
{
    private readonly GelebeDbContext _db;

    public ClienteService(GelebeDbContext db) => _db = db;

    public async Task<List<ClienteDto>> GetAllAsync()
    {
        return await _db.Clientes
            .OrderBy(c => c.Nombre)
            .Select(c => ToDto(c))
            .ToListAsync();
    }

    public async Task<ClienteDto?> GetByIdAsync(int id)
    {
        var c = await _db.Clientes.FindAsync(id);
        return c is null ? null : ToDto(c);
    }

    public async Task<ClienteDto> CreateAsync(ClienteCreateDto dto)
    {
        var cliente = new Cliente
        {
            Nombre = dto.Nombre,
            Telefono = dto.Telefono,
            Email = dto.Email,
            Direccion = dto.Direccion,
            Activo = true
        };
        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync();
        return ToDto(cliente);
    }

    public async Task<ClienteDto?> UpdateAsync(int id, ClienteUpdateDto dto)
    {
        var cliente = await _db.Clientes.FindAsync(id);
        if (cliente is null) return null;

        cliente.Nombre = dto.Nombre;
        cliente.Telefono = dto.Telefono;
        cliente.Email = dto.Email;
        cliente.Direccion = dto.Direccion;
        cliente.Activo = dto.Activo;

        await _db.SaveChangesAsync();
        return ToDto(cliente);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var cliente = await _db.Clientes.FindAsync(id);
        if (cliente is null) return false;

        // Baja lógica
        cliente.Activo = false;
        await _db.SaveChangesAsync();
        return true;
    }

    private static ClienteDto ToDto(Cliente c)
        => new(c.Id, c.Nombre, c.Telefono, c.Email, c.Direccion, c.Activo);
}
