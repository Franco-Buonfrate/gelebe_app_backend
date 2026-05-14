# GeLeBe API — Backend

API REST para el sistema de gestión de Distribuidora GeLeBe.  
Desarrollada con **ASP.NET Core 8** + **Entity Framework Core** + **PostgreSQL**.

---

## Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Cuenta en [Supabase](https://supabase.com/) (plan gratuito incluye PostgreSQL)
- `dotnet-ef` CLI: `dotnet tool install --global dotnet-ef`

---

## Configuración

### 1. Base de datos (Supabase)

1. Crear un proyecto en [supabase.com](https://supabase.com/dashboard)
2. Ir a **Project Settings → Database** y copiar:
   - **Host**: `db.XXXXXX.supabase.co`
   - **Password**: la que elegiste al crear el proyecto
3. La base de datos `postgres` ya existe, no hace falta crearla

### 2. Variables de entorno / appsettings

Editar `appsettings.Development.json` con los datos de tu proyecto Supabase:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=db.TU_PROJECT_REF.supabase.co;Port=5432;Database=postgres;Username=postgres;Password=TU_SUPABASE_DB_PASSWORD;SSL Mode=Require;Trust Server Certificate=true"
  }
}
```

> **Importante:** En producción, usar variables de entorno para `Jwt:Key` y el connection string. La key de JWT debe tener al menos 32 caracteres.
> 
> **Tip:** También podés usar la URI de conexión de Supabase (Settings → Database → Connection string → URI) y convertirla al formato de Npgsql.

### 3. Restaurar paquetes

```bash
cd backend
dotnet restore
```

### 4. Aplicar migraciones

```bash
dotnet ef database update
```

Esto crea todas las tablas y carga los datos seed (proveedores, categorías, productos, clientes y usuario admin).

### 5. Ejecutar

```bash
dotnet run
```

La API estará disponible en `http://localhost:5000`.  
Swagger UI: `http://localhost:5000/swagger`

---

## Autenticación

### Login

```
POST /api/auth/login
```

```json
{
  "username": "admin",
  "password": "GeLeBe2024!"
}
```

Respuesta:
```json
{
  "token": "eyJhbG...",
  "refreshToken": "abc123...",
  "expiration": "2024-01-01T12:00:00Z"
}
```

### Refresh token

```
POST /api/auth/refresh
```

```json
{
  "refreshToken": "abc123..."
}
```

### Usar token

Incluir en header `Authorization`:
```
Authorization: Bearer eyJhbG...
```

---

## Endpoints

### Auth (público)
| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/auth/login` | Login con usuario/contraseña |
| POST | `/api/auth/refresh` | Renovar token con refresh token |

### Clientes
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/clientes` | Listar todos |
| GET | `/api/clientes/{id}` | Obtener por ID |
| POST | `/api/clientes` | Crear |
| PUT | `/api/clientes/{id}` | Actualizar |
| DELETE | `/api/clientes/{id}` | Baja lógica |

### Proveedores
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/proveedores` | Listar todos |
| GET | `/api/proveedores/{id}` | Obtener por ID |
| POST | `/api/proveedores` | Crear |
| PUT | `/api/proveedores/{id}` | Actualizar |
| DELETE | `/api/proveedores/{id}` | Baja lógica |

### Categorías
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/categorias` | Listar todas |
| GET | `/api/categorias/{id}` | Obtener por ID |
| POST | `/api/categorias` | Crear |
| PUT | `/api/categorias/{id}` | Actualizar |
| DELETE | `/api/categorias/{id}` | Eliminar (falla si tiene productos) |

### Productos
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/productos` | Listar todos |
| GET | `/api/productos/{id}` | Obtener por ID |
| GET | `/api/productos/buscar?q=texto` | Buscar por texto (autocompletado) |
| POST | `/api/productos` | Crear |
| PUT | `/api/productos/{id}` | Actualizar |
| DELETE | `/api/productos/{id}` | Baja lógica |
| POST | `/api/productos/actualizar-precios` | Actualización masiva por porcentaje |

### Pedidos
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/pedidos` | Listar con filtros (fechaDesde, fechaHasta, clienteId, estado) |
| GET | `/api/pedidos/{id}` | Obtener por ID con items |
| GET | `/api/pedidos/armado` | Pedidos pendientes/en armado |
| GET | `/api/pedidos/cliente/{clienteId}` | Historial por cliente |
| POST | `/api/pedidos` | Crear pedido con items |
| PUT | `/api/pedidos/{id}` | Actualizar pedido (solo si pendiente) |
| PUT | `/api/pedidos/{id}/estado` | Cambiar estado |
| GET | `/api/pedidos/{id}/items` | Obtener items |
| PUT | `/api/pedidos/{id}/items` | Reemplazar items |

---

## Datos seed incluidos

- **8 proveedores**: EZETA, MALVAR, TYROLIT, BLACK+DECKER, BREMEN, HAMILTON, STANLEY, ACINDAR
- **8 categorías**: BULONERÍA, HERRAMIENTAS, FERRETERÍA GENERAL, ABRASIVOS, ELECTRICIDAD, PINTURAS Y ACCESORIOS, MECHAS Y BROCAS, FIJACIONES
- **7 clientes**: CONSORCIO, ALEJANDRO, FERRETERÍA EL SOL, MARIO, CASA MARTÍNEZ, JORGE, CONSTRUCCIONES LÓPEZ
- **27 productos** de ferretería/industrial con precios en pesos
- **1 usuario**: admin / GeLeBe2024!

---

## Estructura del proyecto

```
backend/
├── Controllers/         # Endpoints REST
│   ├── AuthController.cs
│   ├── ClientesController.cs
│   ├── CategoriasController.cs
│   ├── ProveedoresController.cs
│   ├── ProductosController.cs
│   └── PedidosController.cs
├── Services/            # Lógica de negocio
│   ├── AuthService.cs
│   ├── ClienteService.cs
│   ├── CategoriaService.cs
│   ├── ProveedorService.cs
│   ├── ProductoService.cs
│   └── PedidoService.cs
├── Repositories/        # Acceso a datos genérico
│   ├── IRepository.cs
│   └── Repository.cs
├── Models/              # Entidades de dominio
│   ├── Cliente.cs
│   ├── Proveedor.cs
│   ├── Categoria.cs
│   ├── Producto.cs
│   ├── Pedido.cs
│   ├── ItemPedido.cs
│   ├── EstadoPedido.cs
│   └── Usuario.cs
├── DTOs/                # Data Transfer Objects
│   ├── AuthDtos.cs
│   ├── ClienteDtos.cs
│   ├── CategoriaDtos.cs
│   ├── ProveedorDtos.cs
│   ├── ProductoDtos.cs
│   └── PedidoDtos.cs
├── Data/                # DbContext + Seed
│   ├── GelebeDbContext.cs
│   └── PasswordHasher.cs
├── Migrations/          # EF Core migrations
├── Program.cs           # Configuración y startup
├── appsettings.json
└── appsettings.Development.json
```

---

## Deploy sugerido

- **Backend**: Railway o Render (soporte .NET 8)
- **Base de datos**: Supabase PostgreSQL (ya configurado)
- Variables de entorno a configurar en el hosting:
  - `ConnectionStrings__DefaultConnection` — connection string de Supabase (con SSL)
  - `Jwt__Key` (mínimo 32 caracteres, secreto)
  - `Jwt__Issuer`
  - `Jwt__Audience`
  - `AllowedOrigins__0` (URL del frontend)

### Supabase — notas

- El plan gratuito incluye 500 MB de storage y 2 GB de bandwidth
- La DB ya viene con el schema `public` listo; EF Core crea las tablas con `dotnet ef database update`
- En Supabase Dashboard → SQL Editor podés verificar que las tablas se crearon correctamente
- Connection pooling: si necesitás más conexiones, usar el **Session Mode** pooler (puerto 5432) en lugar del Transaction Mode (puerto 6543), ya que EF Core necesita sesiones
