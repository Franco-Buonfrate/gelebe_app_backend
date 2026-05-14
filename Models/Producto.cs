namespace GelebeApi.Models;

public class Producto
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string? Codigo { get; set; }
    public decimal PrecioUnitario { get; set; }
    public string UnidadVenta { get; set; } = "unidad";
    public int CantidadPorEnvase { get; set; } = 1;
    public bool Activo { get; set; } = true;

    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; } = null!;

    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;

    // Navegación
    public List<ItemPedido> ItemsPedido { get; set; } = new();
}
