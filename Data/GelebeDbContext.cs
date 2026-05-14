using GelebeApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GelebeApi.Data;

public class GelebeDbContext : DbContext
{
    public GelebeDbContext(DbContextOptions<GelebeDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<ItemPedido> ItemsPedido => Set<ItemPedido>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Cliente ──
        modelBuilder.Entity<Cliente>(e =>
        {
            e.ToTable("clientes");
            e.HasKey(c => c.Id);
            e.Property(c => c.Nombre).IsRequired().HasMaxLength(200);
            e.Property(c => c.Telefono).HasMaxLength(50);
            e.Property(c => c.Email).HasMaxLength(200);
            e.Property(c => c.Direccion).HasMaxLength(500);
        });

        // ── Proveedor ──
        modelBuilder.Entity<Proveedor>(e =>
        {
            e.ToTable("proveedores");
            e.HasKey(p => p.Id);
            e.Property(p => p.Nombre).IsRequired().HasMaxLength(200);
            e.Property(p => p.Contacto).HasMaxLength(200);
        });

        // ── Categoría ──
        modelBuilder.Entity<Categoria>(e =>
        {
            e.ToTable("categorias");
            e.HasKey(c => c.Id);
            e.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
        });

        // ── Producto ──
        modelBuilder.Entity<Producto>(e =>
        {
            e.ToTable("productos");
            e.HasKey(p => p.Id);
            e.Property(p => p.Descripcion).IsRequired().HasMaxLength(500);
            e.Property(p => p.Codigo).HasMaxLength(50);
            e.Property(p => p.PrecioUnitario).HasPrecision(18, 2);
            e.Property(p => p.UnidadVenta).HasMaxLength(50).HasDefaultValue("unidad");
            e.Property(p => p.CantidadPorEnvase).HasDefaultValue(1);

            e.HasOne(p => p.Proveedor)
                .WithMany(prov => prov.Productos)
                .HasForeignKey(p => p.ProveedorId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(p => p.Categoria)
                .WithMany(cat => cat.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(p => p.Descripcion);
            e.HasIndex(p => p.Codigo);
        });

        // ── Pedido ──
        modelBuilder.Entity<Pedido>(e =>
        {
            e.ToTable("pedidos");
            e.HasKey(p => p.Id);
            e.Property(p => p.Estado)
                .HasConversion<string>()
                .HasMaxLength(20);
            e.Property(p => p.Notas).HasMaxLength(1000);

            e.HasOne(p => p.Cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(p => p.Fecha);
            e.HasIndex(p => p.Estado);
        });

        // ── ItemPedido ──
        modelBuilder.Entity<ItemPedido>(e =>
        {
            e.ToTable("items_pedido");
            e.HasKey(i => i.Id);
            e.Property(i => i.PrecioUnitario).HasPrecision(18, 2);

            e.HasOne(i => i.Pedido)
                .WithMany(p => p.Items)
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(i => i.Producto)
                .WithMany(p => p.ItemsPedido)
                .HasForeignKey(i => i.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Usuario ──
        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("usuarios");
            e.HasKey(u => u.Id);
            e.Property(u => u.Username).IsRequired().HasMaxLength(100);
            e.Property(u => u.PasswordHash).IsRequired().HasMaxLength(200);
            e.Property(u => u.RefreshToken).HasMaxLength(500);
            e.HasIndex(u => u.Username).IsUnique();
        });

        // ── Seed Data ──
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Proveedores
        modelBuilder.Entity<Proveedor>().HasData(
            new Proveedor { Id = 1, Nombre = "EZETA", Contacto = "ventas@ezeta.com.ar", Activo = true },
            new Proveedor { Id = 2, Nombre = "MALVAR", Contacto = "info@malvar.com.ar", Activo = true },
            new Proveedor { Id = 3, Nombre = "TYROLIT", Contacto = "ventas@tyrolit.com.ar", Activo = true },
            new Proveedor { Id = 4, Nombre = "BLACK+DECKER", Contacto = "distribuidores@blackdecker.com", Activo = true },
            new Proveedor { Id = 5, Nombre = "BREMEN", Contacto = "comercial@bremen.com.ar", Activo = true },
            new Proveedor { Id = 6, Nombre = "HAMILTON", Contacto = "ventas@hamilton.com.ar", Activo = true },
            new Proveedor { Id = 7, Nombre = "STANLEY", Contacto = "stanley@sbdinc.com", Activo = true },
            new Proveedor { Id = 8, Nombre = "ACINDAR", Contacto = "ventas@acindar.com.ar", Activo = true }
        );

        // Categorías
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "BULONERÍA" },
            new Categoria { Id = 2, Nombre = "HERRAMIENTAS" },
            new Categoria { Id = 3, Nombre = "FERRETERÍA GENERAL" },
            new Categoria { Id = 4, Nombre = "ABRASIVOS" },
            new Categoria { Id = 5, Nombre = "ELECTRICIDAD" },
            new Categoria { Id = 6, Nombre = "PINTURAS Y ACCESORIOS" },
            new Categoria { Id = 7, Nombre = "MECHAS Y BROCAS" },
            new Categoria { Id = 8, Nombre = "FIJACIONES" }
        );

        // Clientes
        modelBuilder.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nombre = "CONSORCIO", Telefono = "011-4555-1234", Activo = true },
            new Cliente { Id = 2, Nombre = "ALEJANDRO", Telefono = "011-4555-5678", Activo = true },
            new Cliente { Id = 3, Nombre = "FERRETERÍA EL SOL", Telefono = "011-4555-9012", Email = "elsol@gmail.com", Activo = true },
            new Cliente { Id = 4, Nombre = "MARIO", Telefono = "011-4555-3456", Activo = true },
            new Cliente { Id = 5, Nombre = "CASA MARTÍNEZ", Telefono = "011-4555-7890", Direccion = "Av. Rivadavia 1234", Activo = true },
            new Cliente { Id = 6, Nombre = "JORGE", Telefono = "011-4555-2345", Activo = true },
            new Cliente { Id = 7, Nombre = "CONSTRUCCIONES LÓPEZ", Telefono = "011-4555-6789", Email = "lopez.const@gmail.com", Activo = true }
        );

        // Productos
        modelBuilder.Entity<Producto>().HasData(
            // BULONERÍA - EZETA
            new Producto { Id = 1, Descripcion = "TORNILLO AUTOPERFORANTE 8x1\" (ENVASE X 100 UN)", Codigo = "EZ-TAP-801", PrecioUnitario = 4500.00m, UnidadVenta = "envase", CantidadPorEnvase = 100, Activo = true, ProveedorId = 1, CategoriaId = 1 },
            new Producto { Id = 2, Descripcion = "TORNILLO PARA MADERA 4x40mm (ENVASE X 50 UN)", Codigo = "EZ-TM-440", PrecioUnitario = 2800.00m, UnidadVenta = "envase", CantidadPorEnvase = 50, Activo = true, ProveedorId = 1, CategoriaId = 1 },
            new Producto { Id = 3, Descripcion = "BULÓN HEXAGONAL 8x50mm GRADO 8.8", Codigo = "EZ-BH-850", PrecioUnitario = 350.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 1, CategoriaId = 1 },
            new Producto { Id = 4, Descripcion = "TUERCA HEXAGONAL 8mm ZINCADA (ENVASE X 100 UN)", Codigo = "EZ-TH-8Z", PrecioUnitario = 3200.00m, UnidadVenta = "envase", CantidadPorEnvase = 100, Activo = true, ProveedorId = 1, CategoriaId = 1 },
            new Producto { Id = 5, Descripcion = "ARANDELA PLANA 8mm ZINCADA (ENVASE X 100 UN)", Codigo = "EZ-AP-8Z", PrecioUnitario = 1800.00m, UnidadVenta = "envase", CantidadPorEnvase = 100, Activo = true, ProveedorId = 1, CategoriaId = 1 },

            // ABRASIVOS - TYROLIT
            new Producto { Id = 6, Descripcion = "DISCO DE CORTE 115x1.0mm ACERO INOX TYROLIT", Codigo = "TY-DC-115", PrecioUnitario = 1200.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 3, CategoriaId = 4 },
            new Producto { Id = 7, Descripcion = "DISCO DE CORTE 180x1.6mm TYROLIT SECUR", Codigo = "TY-DC-180", PrecioUnitario = 2800.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 3, CategoriaId = 4 },
            new Producto { Id = 8, Descripcion = "DISCO FLAP 115mm GRANO 60 TYROLIT", Codigo = "TY-DF-11560", PrecioUnitario = 2400.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 3, CategoriaId = 4 },
            new Producto { Id = 9, Descripcion = "DISCO DE DESBASTE 115x6.4mm TYROLIT", Codigo = "TY-DD-115", PrecioUnitario = 1900.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 3, CategoriaId = 4 },

            // HERRAMIENTAS - STANLEY
            new Producto { Id = 10, Descripcion = "LLAVE COMBINADA 10mm STANLEY", Codigo = "ST-LC-10", PrecioUnitario = 3500.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 7, CategoriaId = 2 },
            new Producto { Id = 11, Descripcion = "JUEGO LLAVES COMBINADAS 6-22mm STANLEY (12 PCS)", Codigo = "ST-JLC-622", PrecioUnitario = 35000.00m, UnidadVenta = "juego", CantidadPorEnvase = 12, Activo = true, ProveedorId = 7, CategoriaId = 2 },
            new Producto { Id = 12, Descripcion = "CINTA MÉTRICA 5m x 19mm STANLEY GLOBAL PLUS", Codigo = "ST-CM-5", PrecioUnitario = 5800.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 7, CategoriaId = 2 },
            new Producto { Id = 13, Descripcion = "DESTORNILLADOR PHILLIPS PH2x150mm STANLEY", Codigo = "ST-DPH2", PrecioUnitario = 4200.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 7, CategoriaId = 2 },

            // HERRAMIENTAS ELÉCTRICAS - BLACK+DECKER
            new Producto { Id = 14, Descripcion = "TALADRO PERCUTOR 13mm 550W BLACK+DECKER TB550", Codigo = "BD-TP-550", PrecioUnitario = 85000.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 4, CategoriaId = 2 },
            new Producto { Id = 15, Descripcion = "AMOLADORA ANGULAR 115mm 820W BLACK+DECKER G720", Codigo = "BD-AA-820", PrecioUnitario = 72000.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 4, CategoriaId = 2 },

            // MECHAS - BREMEN
            new Producto { Id = 16, Descripcion = "MECHA ACERO RÁPIDO 0.50mm ($ X UN – ENVASE X 10 UN)", Codigo = "BR-MAR-050", PrecioUnitario = 450.00m, UnidadVenta = "envase", CantidadPorEnvase = 10, Activo = true, ProveedorId = 5, CategoriaId = 7 },
            new Producto { Id = 17, Descripcion = "MECHA ACERO RÁPIDO 6.00mm BREMEN", Codigo = "BR-MAR-600", PrecioUnitario = 1200.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 5, CategoriaId = 7 },
            new Producto { Id = 18, Descripcion = "MECHA ACERO RÁPIDO 10.00mm BREMEN", Codigo = "BR-MAR-1000", PrecioUnitario = 2800.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 5, CategoriaId = 7 },
            new Producto { Id = 19, Descripcion = "JUEGO MECHAS ACERO RÁPIDO 1-10mm BREMEN (19 PCS)", Codigo = "BR-JM-110", PrecioUnitario = 18500.00m, UnidadVenta = "juego", CantidadPorEnvase = 19, Activo = true, ProveedorId = 5, CategoriaId = 7 },

            // FERRETERÍA GENERAL - MALVAR
            new Producto { Id = 20, Descripcion = "CANDADO BRONCEADO 40mm MALVAR", Codigo = "MV-CB-40", PrecioUnitario = 4500.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 2, CategoriaId = 3 },
            new Producto { Id = 21, Descripcion = "BISAGRA POMELA 3x3\" BRONCEADA (PAR)", Codigo = "MV-BP-33", PrecioUnitario = 1800.00m, UnidadVenta = "par", CantidadPorEnvase = 2, Activo = true, ProveedorId = 2, CategoriaId = 3 },
            new Producto { Id = 22, Descripcion = "CERRADURA DE EMBUTIR KALLAY 4003", Codigo = "MV-CE-4003", PrecioUnitario = 22000.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 2, CategoriaId = 3 },

            // FIJACIONES - ACINDAR
            new Producto { Id = 23, Descripcion = "CLAVO CON CABEZA 2\" (50mm) (KG)", Codigo = "AC-CC-2", PrecioUnitario = 2500.00m, UnidadVenta = "kg", CantidadPorEnvase = 1, Activo = true, ProveedorId = 8, CategoriaId = 8 },
            new Producto { Id = 24, Descripcion = "ALAMBRE GALVANIZADO N°17 (KG)", Codigo = "AC-AG-17", PrecioUnitario = 3200.00m, UnidadVenta = "kg", CantidadPorEnvase = 1, Activo = true, ProveedorId = 8, CategoriaId = 8 },

            // ELECTRICIDAD - HAMILTON
            new Producto { Id = 25, Descripcion = "CABLE UNIPOLAR 2.5mm² ROJO (ROLLO X 100m)", Codigo = "HM-CU-25R", PrecioUnitario = 42000.00m, UnidadVenta = "rollo", CantidadPorEnvase = 1, Activo = true, ProveedorId = 6, CategoriaId = 5 },
            new Producto { Id = 26, Descripcion = "CABLE UNIPOLAR 1.5mm² CELESTE (ROLLO X 100m)", Codigo = "HM-CU-15C", PrecioUnitario = 28000.00m, UnidadVenta = "rollo", CantidadPorEnvase = 1, Activo = true, ProveedorId = 6, CategoriaId = 5 },
            new Producto { Id = 27, Descripcion = "CINTA AISLADORA 19mm x 20m HAMILTON NEGRA", Codigo = "HM-CA-20N", PrecioUnitario = 1500.00m, UnidadVenta = "unidad", CantidadPorEnvase = 1, Activo = true, ProveedorId = 6, CategoriaId = 5 }
        );

        // Usuario admin - password: "GeLeBe2024!" (hash BCrypt)
        modelBuilder.Entity<Usuario>().HasData(
            new Usuario
            {
                Id = 1,
                Username = "admin",
                // Hash generado con BCrypt para "GeLeBe2024!"
                PasswordHash = "$2a$11$K7VqVe0xYv5yPXQ0nGRvXOa0EqFq3K1Yq9N5pJ0z7JcXqDz3m6Xvi"
            }
        );
    }
}
