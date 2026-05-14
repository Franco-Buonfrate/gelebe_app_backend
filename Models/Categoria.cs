namespace GelebeApi.Models;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    // Navegación
    public List<Producto> Productos { get; set; } = new();
}
