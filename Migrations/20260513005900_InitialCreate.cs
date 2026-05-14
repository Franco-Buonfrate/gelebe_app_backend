using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GelebeApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Telefono = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Direccion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "proveedores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Contacto = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proveedores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RefreshToken = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RefreshTokenExpiry = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "pedidos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Notas = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ClienteId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pedidos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pedidos_clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "productos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PrecioUnitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    UnidadVenta = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "unidad"),
                    CantidadPorEnvase = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    ProveedorId = table.Column<int>(type: "integer", nullable: false),
                    CategoriaId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_productos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_productos_categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_productos_proveedores_ProveedorId",
                        column: x => x.ProveedorId,
                        principalTable: "proveedores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "items_pedido",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PedidoId = table.Column<int>(type: "integer", nullable: false),
                    ProductoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_items_pedido", x => x.Id);
                    table.ForeignKey(
                        name: "FK_items_pedido_pedidos_PedidoId",
                        column: x => x.PedidoId,
                        principalTable: "pedidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_items_pedido_productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "categorias",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "BULONERÍA" },
                    { 2, "HERRAMIENTAS" },
                    { 3, "FERRETERÍA GENERAL" },
                    { 4, "ABRASIVOS" },
                    { 5, "ELECTRICIDAD" },
                    { 6, "PINTURAS Y ACCESORIOS" },
                    { 7, "MECHAS Y BROCAS" },
                    { 8, "FIJACIONES" }
                });

            migrationBuilder.InsertData(
                table: "clientes",
                columns: new[] { "Id", "Activo", "Direccion", "Email", "Nombre", "Telefono" },
                values: new object[,]
                {
                    { 1, true, null, null, "CONSORCIO", "011-4555-1234" },
                    { 2, true, null, null, "ALEJANDRO", "011-4555-5678" },
                    { 3, true, null, "elsol@gmail.com", "FERRETERÍA EL SOL", "011-4555-9012" },
                    { 4, true, null, null, "MARIO", "011-4555-3456" },
                    { 5, true, "Av. Rivadavia 1234", null, "CASA MARTÍNEZ", "011-4555-7890" },
                    { 6, true, null, null, "JORGE", "011-4555-2345" },
                    { 7, true, null, "lopez.const@gmail.com", "CONSTRUCCIONES LÓPEZ", "011-4555-6789" }
                });

            migrationBuilder.InsertData(
                table: "proveedores",
                columns: new[] { "Id", "Activo", "Contacto", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "ventas@ezeta.com.ar", "EZETA" },
                    { 2, true, "info@malvar.com.ar", "MALVAR" },
                    { 3, true, "ventas@tyrolit.com.ar", "TYROLIT" },
                    { 4, true, "distribuidores@blackdecker.com", "BLACK+DECKER" },
                    { 5, true, "comercial@bremen.com.ar", "BREMEN" },
                    { 6, true, "ventas@hamilton.com.ar", "HAMILTON" },
                    { 7, true, "stanley@sbdinc.com", "STANLEY" },
                    { 8, true, "ventas@acindar.com.ar", "ACINDAR" }
                });

            migrationBuilder.InsertData(
                table: "usuarios",
                columns: new[] { "Id", "PasswordHash", "RefreshToken", "RefreshTokenExpiry", "Username" },
                values: new object[] { 1, "$2a$11$K7VqVe0xYv5yPXQ0nGRvXOa0EqFq3K1Yq9N5pJ0z7JcXqDz3m6Xvi", null, null, "admin" });

            migrationBuilder.InsertData(
                table: "productos",
                columns: new[] { "Id", "Activo", "CantidadPorEnvase", "CategoriaId", "Codigo", "Descripcion", "PrecioUnitario", "ProveedorId", "UnidadVenta" },
                values: new object[,]
                {
                    { 1, true, 100, 1, "EZ-TAP-801", "TORNILLO AUTOPERFORANTE 8x1\" (ENVASE X 100 UN)", 4500.00m, 1, "envase" },
                    { 2, true, 50, 1, "EZ-TM-440", "TORNILLO PARA MADERA 4x40mm (ENVASE X 50 UN)", 2800.00m, 1, "envase" },
                    { 3, true, 1, 1, "EZ-BH-850", "BULÓN HEXAGONAL 8x50mm GRADO 8.8", 350.00m, 1, "unidad" },
                    { 4, true, 100, 1, "EZ-TH-8Z", "TUERCA HEXAGONAL 8mm ZINCADA (ENVASE X 100 UN)", 3200.00m, 1, "envase" },
                    { 5, true, 100, 1, "EZ-AP-8Z", "ARANDELA PLANA 8mm ZINCADA (ENVASE X 100 UN)", 1800.00m, 1, "envase" },
                    { 6, true, 1, 4, "TY-DC-115", "DISCO DE CORTE 115x1.0mm ACERO INOX TYROLIT", 1200.00m, 3, "unidad" },
                    { 7, true, 1, 4, "TY-DC-180", "DISCO DE CORTE 180x1.6mm TYROLIT SECUR", 2800.00m, 3, "unidad" },
                    { 8, true, 1, 4, "TY-DF-11560", "DISCO FLAP 115mm GRANO 60 TYROLIT", 2400.00m, 3, "unidad" },
                    { 9, true, 1, 4, "TY-DD-115", "DISCO DE DESBASTE 115x6.4mm TYROLIT", 1900.00m, 3, "unidad" },
                    { 10, true, 1, 2, "ST-LC-10", "LLAVE COMBINADA 10mm STANLEY", 3500.00m, 7, "unidad" },
                    { 11, true, 12, 2, "ST-JLC-622", "JUEGO LLAVES COMBINADAS 6-22mm STANLEY (12 PCS)", 35000.00m, 7, "juego" },
                    { 12, true, 1, 2, "ST-CM-5", "CINTA MÉTRICA 5m x 19mm STANLEY GLOBAL PLUS", 5800.00m, 7, "unidad" },
                    { 13, true, 1, 2, "ST-DPH2", "DESTORNILLADOR PHILLIPS PH2x150mm STANLEY", 4200.00m, 7, "unidad" },
                    { 14, true, 1, 2, "BD-TP-550", "TALADRO PERCUTOR 13mm 550W BLACK+DECKER TB550", 85000.00m, 4, "unidad" },
                    { 15, true, 1, 2, "BD-AA-820", "AMOLADORA ANGULAR 115mm 820W BLACK+DECKER G720", 72000.00m, 4, "unidad" },
                    { 16, true, 10, 7, "BR-MAR-050", "MECHA ACERO RÁPIDO 0.50mm ($ X UN – ENVASE X 10 UN)", 450.00m, 5, "envase" },
                    { 17, true, 1, 7, "BR-MAR-600", "MECHA ACERO RÁPIDO 6.00mm BREMEN", 1200.00m, 5, "unidad" },
                    { 18, true, 1, 7, "BR-MAR-1000", "MECHA ACERO RÁPIDO 10.00mm BREMEN", 2800.00m, 5, "unidad" },
                    { 19, true, 19, 7, "BR-JM-110", "JUEGO MECHAS ACERO RÁPIDO 1-10mm BREMEN (19 PCS)", 18500.00m, 5, "juego" },
                    { 20, true, 1, 3, "MV-CB-40", "CANDADO BRONCEADO 40mm MALVAR", 4500.00m, 2, "unidad" },
                    { 21, true, 2, 3, "MV-BP-33", "BISAGRA POMELA 3x3\" BRONCEADA (PAR)", 1800.00m, 2, "par" },
                    { 22, true, 1, 3, "MV-CE-4003", "CERRADURA DE EMBUTIR KALLAY 4003", 22000.00m, 2, "unidad" },
                    { 23, true, 1, 8, "AC-CC-2", "CLAVO CON CABEZA 2\" (50mm) (KG)", 2500.00m, 8, "kg" },
                    { 24, true, 1, 8, "AC-AG-17", "ALAMBRE GALVANIZADO N°17 (KG)", 3200.00m, 8, "kg" },
                    { 25, true, 1, 5, "HM-CU-25R", "CABLE UNIPOLAR 2.5mm² ROJO (ROLLO X 100m)", 42000.00m, 6, "rollo" },
                    { 26, true, 1, 5, "HM-CU-15C", "CABLE UNIPOLAR 1.5mm² CELESTE (ROLLO X 100m)", 28000.00m, 6, "rollo" },
                    { 27, true, 1, 5, "HM-CA-20N", "CINTA AISLADORA 19mm x 20m HAMILTON NEGRA", 1500.00m, 6, "unidad" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_items_pedido_PedidoId",
                table: "items_pedido",
                column: "PedidoId");

            migrationBuilder.CreateIndex(
                name: "IX_items_pedido_ProductoId",
                table: "items_pedido",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_ClienteId",
                table: "pedidos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_Estado",
                table: "pedidos",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_Fecha",
                table: "pedidos",
                column: "Fecha");

            migrationBuilder.CreateIndex(
                name: "IX_productos_CategoriaId",
                table: "productos",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_productos_Codigo",
                table: "productos",
                column: "Codigo");

            migrationBuilder.CreateIndex(
                name: "IX_productos_Descripcion",
                table: "productos",
                column: "Descripcion");

            migrationBuilder.CreateIndex(
                name: "IX_productos_ProveedorId",
                table: "productos",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_Username",
                table: "usuarios",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "items_pedido");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "pedidos");

            migrationBuilder.DropTable(
                name: "productos");

            migrationBuilder.DropTable(
                name: "clientes");

            migrationBuilder.DropTable(
                name: "categorias");

            migrationBuilder.DropTable(
                name: "proveedores");
        }
    }
}
