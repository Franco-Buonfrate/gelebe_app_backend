using GelebeApi.DTOs;
using GelebeApi.Models;
using GelebeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace GelebeApi.Services;

public interface IProductoService
{
    Task<List<ProductoDto>> GetAllAsync();
    Task<ProductoDto?> GetByIdAsync(int id);
    Task<List<ProductoBusquedaDto>> BuscarAsync(string query);
    Task<ProductoDto> CreateAsync(ProductoCreateDto dto);
    Task<ProductoDto?> UpdateAsync(int id, ProductoUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<int> ActualizarPreciosMasivamenteAsync(ActualizacionMasivaPreciosDto dto);
}

public class ProductoService : IProductoService
{
    private readonly GelebeDbContext _db;

    public ProductoService(GelebeDbContext db) => _db = db;

    public async Task<List<ProductoDto>> GetAllAsync()
    {
        return await _db.Productos
            .Include(p => p.Proveedor)
            .Include(p => p.Categoria)
            .OrderBy(p => p.Descripcion)
            .Select(p => ToDto(p))
            .ToListAsync();
    }

    public async Task<ProductoDto?> GetByIdAsync(int id)
    {
        var p = await _db.Productos
            .Include(p => p.Proveedor)
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);

        return p is null ? null : ToDto(p);
    }

    public async Task<List<ProductoBusquedaDto>> BuscarAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return new();

        var terms = query.ToUpper().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var queryable = _db.Productos
            .Include(p => p.Proveedor)
            .Where(p => p.Activo);

        // Buscar productos que contengan todos los términos en su descripción
        foreach (var term in terms)
        {
            queryable = queryable.Where(p =>
                p.Descripcion.ToUpper().Contains(term) ||
                (p.Codigo != null && p.Codigo.ToUpper().Contains(term)) ||
                p.Proveedor.Nombre.ToUpper().Contains(term));
        }

        return await queryable
            .OrderBy(p => p.Descripcion)
            .Take(20)
            .Select(p => new ProductoBusquedaDto(
                p.Id,
                p.Descripcion,
                p.PrecioUnitario,
                p.UnidadVenta,
                p.CantidadPorEnvase,
                p.Proveedor.Nombre))
            .ToListAsync();
    }

    public async Task<ProductoDto> CreateAsync(ProductoCreateDto dto)
    {
        var producto = new Producto
        {
            Descripcion = dto.Descripcion,
            Codigo = dto.Codigo,
            PrecioUnitario = dto.PrecioUnitario,
            UnidadVenta = dto.UnidadVenta ?? "unidad",
            CantidadPorEnvase = dto.CantidadPorEnvase > 0 ? dto.CantidadPorEnvase : 1,
            Activo = true,
            ProveedorId = dto.ProveedorId,
            CategoriaId = dto.CategoriaId
        };

        _db.Productos.Add(producto);
        await _db.SaveChangesAsync();

        // Recargar con navegaciones
        await _db.Entry(producto).Reference(p => p.Proveedor).LoadAsync();
        await _db.Entry(producto).Reference(p => p.Categoria).LoadAsync();

        return ToDto(producto);
    }

    public async Task<ProductoDto?> UpdateAsync(int id, ProductoUpdateDto dto)
    {
        var producto = await _db.Productos
            .Include(p => p.Proveedor)
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null) return null;

        producto.Descripcion = dto.Descripcion;
        producto.Codigo = dto.Codigo;
        producto.PrecioUnitario = dto.PrecioUnitario;
        producto.UnidadVenta = dto.UnidadVenta ?? "unidad";
        producto.CantidadPorEnvase = dto.CantidadPorEnvase > 0 ? dto.CantidadPorEnvase : 1;
        producto.Activo = dto.Activo;
        producto.ProveedorId = dto.ProveedorId;
        producto.CategoriaId = dto.CategoriaId;

        await _db.SaveChangesAsync();

        // Recargar en caso de que cambió FK
        await _db.Entry(producto).Reference(p => p.Proveedor).LoadAsync();
        await _db.Entry(producto).Reference(p => p.Categoria).LoadAsync();

        return ToDto(producto);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var producto = await _db.Productos.FindAsync(id);
        if (producto is null) return false;

        // Baja lógica
        producto.Activo = false;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<int> ActualizarPreciosMasivamenteAsync(ActualizacionMasivaPreciosDto dto)
    {
        var query = _db.Productos.Where(p => p.Activo);

        if (dto.ProveedorId.HasValue)
            query = query.Where(p => p.ProveedorId == dto.ProveedorId.Value);

        if (dto.CategoriaId.HasValue)
            query = query.Where(p => p.CategoriaId == dto.CategoriaId.Value);

        var productos = await query.ToListAsync();
        var factor = 1 + (dto.Porcentaje / 100m);

        foreach (var p in productos)
        {
            p.PrecioUnitario = Math.Round(p.PrecioUnitario * factor, 2);
        }

        await _db.SaveChangesAsync();
        return productos.Count;
    }

    private static ProductoDto ToDto(Producto p)
        => new(
            p.Id, p.Descripcion, p.Codigo, p.PrecioUnitario,
            p.UnidadVenta, p.CantidadPorEnvase, p.Activo,
            p.ProveedorId, p.Proveedor.Nombre,
            p.CategoriaId, p.Categoria.Nombre
        );
}
