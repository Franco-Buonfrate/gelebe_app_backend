namespace GelebeApi.Models;

public class Proveedor
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Contacto { get; set; }
    public bool Activo { get; set; } = true;

    // Navegación
    public List<Producto> Productos { get; set; } = new();
}
