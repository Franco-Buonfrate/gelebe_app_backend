namespace GelebeApi.Models;

public class Pedido
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
    public string? Notas { get; set; }

    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    // Navegación
    public List<ItemPedido> Items { get; set; } = new();
}
