using GelebeApi.DTOs;
using GelebeApi.Models;
using GelebeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace GelebeApi.Services;

public interface IPedidoService
{
    Task<List<PedidoResumenDto>> GetAllAsync(DateTime? fechaDesde, DateTime? fechaHasta, int? clienteId, string? estado);
    Task<PedidoDto?> GetByIdAsync(int id);
    Task<List<PedidoDto>> GetPendientesArmadoAsync();
    Task<PedidoDto> CreateAsync(PedidoCreateDto dto);
    Task<PedidoDto?> UpdateAsync(int id, PedidoUpdateDto dto);
    Task<PedidoDto?> CambiarEstadoAsync(int id, string nuevoEstado);
    Task<List<PedidoResumenDto>> GetByClienteAsync(int clienteId);
}

public class PedidoService : IPedidoService
{
    private readonly GelebeDbContext _db;

    public PedidoService(GelebeDbContext db) => _db = db;

    public async Task<List<PedidoResumenDto>> GetAllAsync(
        DateTime? fechaDesde, DateTime? fechaHasta, int? clienteId, string? estado)
    {
        var query = _db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Items)
            .AsQueryable();

        if (fechaDesde.HasValue)
            query = query.Where(p => p.Fecha >= fechaDesde.Value);

        if (fechaHasta.HasValue)
            query = query.Where(p => p.Fecha <= fechaHasta.Value);

        if (clienteId.HasValue)
            query = query.Where(p => p.ClienteId == clienteId.Value);

        if (!string.IsNullOrEmpty(estado) && Enum.TryParse<EstadoPedido>(estado, true, out var estadoEnum))
            query = query.Where(p => p.Estado == estadoEnum);

        return await query
            .OrderByDescending(p => p.Fecha)
            .Select(p => new PedidoResumenDto(
                p.Id,
                p.Fecha,
                p.Estado.ToString(),
                p.ClienteId,
                p.Cliente.Nombre,
                p.Items.Count,
                p.Items.Sum(i => i.Cantidad * i.PrecioUnitario)
            ))
            .ToListAsync();
    }

    public async Task<PedidoDto?> GetByIdAsync(int id)
    {
        var pedido = await _db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Items)
                .ThenInclude(i => i.Producto)
            .FirstOrDefaultAsync(p => p.Id == id);

        return pedido is null ? null : ToDto(pedido);
    }

    public async Task<List<PedidoDto>> GetPendientesArmadoAsync()
    {
        return await _db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Items)
                .ThenInclude(i => i.Producto)
            .Where(p => p.Estado == EstadoPedido.Pendiente || p.Estado == EstadoPedido.EnArmado)
            .OrderBy(p => p.Fecha)
            .Select(p => ToDto(p))
            .ToListAsync();
    }

    public async Task<PedidoDto> CreateAsync(PedidoCreateDto dto)
    {
        // Validar que el cliente exista
        var clienteExists = await _db.Clientes.AnyAsync(c => c.Id == dto.ClienteId);
        if (!clienteExists)
            throw new InvalidOperationException("El cliente especificado no existe.");

        var pedido = new Pedido
        {
            Fecha = dto.Fecha ?? DateTime.UtcNow,
            Estado = EstadoPedido.Pendiente,
            Notas = dto.Notas,
            ClienteId = dto.ClienteId,
            Items = new List<ItemPedido>()
        };

        foreach (var itemDto in dto.Items)
        {
            var producto = await _db.Productos.FindAsync(itemDto.ProductoId);
            if (producto is null)
                throw new InvalidOperationException($"El producto con ID {itemDto.ProductoId} no existe.");

            pedido.Items.Add(new ItemPedido
            {
                ProductoId = itemDto.ProductoId,
                Cantidad = itemDto.Cantidad,
                // El precio queda fijo al momento del pedido
                PrecioUnitario = itemDto.PrecioUnitario ?? producto.PrecioUnitario
            });
        }

        _db.Pedidos.Add(pedido);
        await _db.SaveChangesAsync();

        // Recargar con navegaciones
        await _db.Entry(pedido).Reference(p => p.Cliente).LoadAsync();
        foreach (var item in pedido.Items)
        {
            await _db.Entry(item).Reference(i => i.Producto).LoadAsync();
        }

        return ToDto(pedido);
    }

    public async Task<PedidoDto?> UpdateAsync(int id, PedidoUpdateDto dto)
    {
        var pedido = await _db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Items)
                .ThenInclude(i => i.Producto)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido is null) return null;

        // Solo se puede editar si está pendiente
        if (pedido.Estado != EstadoPedido.Pendiente)
            throw new InvalidOperationException("Solo se pueden editar pedidos en estado Pendiente.");

        if (dto.Notas is not null)
            pedido.Notas = dto.Notas;

        if (dto.Items is not null)
        {
            // Reemplazar items existentes
            _db.ItemsPedido.RemoveRange(pedido.Items);

            pedido.Items = new List<ItemPedido>();
            foreach (var itemDto in dto.Items)
            {
                var producto = await _db.Productos.FindAsync(itemDto.ProductoId);
                if (producto is null)
                    throw new InvalidOperationException($"El producto con ID {itemDto.ProductoId} no existe.");

                pedido.Items.Add(new ItemPedido
                {
                    PedidoId = id,
                    ProductoId = itemDto.ProductoId,
                    Cantidad = itemDto.Cantidad,
                    PrecioUnitario = itemDto.PrecioUnitario ?? producto.PrecioUnitario
                });
            }
        }

        await _db.SaveChangesAsync();

        // Recargar
        foreach (var item in pedido.Items)
        {
            await _db.Entry(item).Reference(i => i.Producto).LoadAsync();
        }

        return ToDto(pedido);
    }

    public async Task<PedidoDto?> CambiarEstadoAsync(int id, string nuevoEstado)
    {
        var pedido = await _db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Items)
                .ThenInclude(i => i.Producto)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido is null) return null;

        if (!Enum.TryParse<EstadoPedido>(nuevoEstado, true, out var estadoEnum))
            throw new InvalidOperationException($"Estado '{nuevoEstado}' no es válido. Usar: Pendiente, EnArmado, Armado, Facturado.");

        // Validar transición de estado
        ValidarTransicionEstado(pedido.Estado, estadoEnum);

        pedido.Estado = estadoEnum;
        await _db.SaveChangesAsync();

        return ToDto(pedido);
    }

    public async Task<List<PedidoResumenDto>> GetByClienteAsync(int clienteId)
    {
        return await _db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Items)
            .Where(p => p.ClienteId == clienteId)
            .OrderByDescending(p => p.Fecha)
            .Select(p => new PedidoResumenDto(
                p.Id,
                p.Fecha,
                p.Estado.ToString(),
                p.ClienteId,
                p.Cliente.Nombre,
                p.Items.Count,
                p.Items.Sum(i => i.Cantidad * i.PrecioUnitario)
            ))
            .ToListAsync();
    }

    private static void ValidarTransicionEstado(EstadoPedido actual, EstadoPedido nuevo)
    {
        var transicionesValidas = new Dictionary<EstadoPedido, EstadoPedido[]>
        {
            [EstadoPedido.Pendiente] = new[] { EstadoPedido.EnArmado, EstadoPedido.Armado },
            [EstadoPedido.EnArmado] = new[] { EstadoPedido.Armado, EstadoPedido.Pendiente },
            [EstadoPedido.Armado] = new[] { EstadoPedido.Facturado, EstadoPedido.EnArmado },
            [EstadoPedido.Facturado] = Array.Empty<EstadoPedido>()
        };

        if (!transicionesValidas[actual].Contains(nuevo))
            throw new InvalidOperationException(
                $"No se puede pasar de '{actual}' a '{nuevo}'.");
    }

    private static PedidoDto ToDto(Pedido p)
        => new(
            p.Id,
            p.Fecha,
            p.Estado.ToString(),
            p.Notas,
            p.ClienteId,
            p.Cliente.Nombre,
            p.Items.Select(i => new ItemPedidoDto(
                i.Id,
                i.Cantidad,
                i.PrecioUnitario,
                i.ProductoId,
                i.Producto.Descripcion
            )).ToList()
        );
}
