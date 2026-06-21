# Gestor de Despacho de Mercadería

TP Integrador — Programación III  
Universidad Gastón Dachary

---

## Índice

1. [¿Qué es este proyecto?](#1-qué-es-este-proyecto)
2. [Tecnologías usadas (y por qué)](#2-tecnologías-usadas-y-por-qué)
3. [Cómo ejecutar el proyecto](#3-cómo-ejecutar-el-proyecto)
4. [Arquitectura MVC](#4-arquitectura-mvc)
5. [Modelo de datos](#5-modelo-de-datos)
6. [Recorrido del código](#6-recorrido-del-código)
   - 6.1 Program.cs — el punto de entrada
   - 6.2 ApplicationDbContext — la conexión con la base
   - 6.3 Models — las entidades del dominio
   - 6.4 Controllers — la lógica de las pantallas
   - 6.5 Views — el HTML dinámico con Razor
   - 6.6 Layout y parciales — estructura común
7. [Flujo completo: creación de un pedido](#7-flujo-completo-creación-de-un-pedido)
8. [Preguntas frecuentes para la defensa](#8-preguntas-frecuentes-para-la-defensa)

---

## 1. ¿Qué es este proyecto?

Es un **sistema web** para gestionar el despacho de mercadería. Permite:

- Dar de **alta**, **modificar** y **eliminar** clientes, direcciones y productos (ABM).
- **Iniciar sesión** con usuario y contraseña para operar el sistema.
- **Crear pedidos**: seleccionar un cliente, agregar productos por código, ver el detalle en vivo y confirmar.
- Ver el **detalle de pedidos** confirmados en modo solo lectura.
- (Admin) **Administrar usuarios** y **ver todos los pedidos** con búsqueda.

---

## 2. Tecnologías usadas (y por qué)

| Tecnología | ¿Qué es? | ¿Por qué la usamos? |
|---|---|---|
| **ASP.NET Core MVC** | Framework web de Microsoft | Es el que pidió la cátedra. Es moderno, multiplataforma y sigue el patrón MVC. |
| **C#** | Lenguaje de programación | Es el lenguaje de .NET. Se usa para escribir toda la lógica del servidor. |
| **Entity Framework Core** | ORM (Object-Relational Mapper) | Permite trabajar con la base de datos usando objetos de C# en vez de escribir SQL. |
| **SQLite** | Motor de base de datos | No necesita instalación ni servidor. La DB es un archivo (`.db`). Portable. |
| **ASP.NET Core Identity** | Sistema de autenticación | Maneja login, registro, contraseñas, roles sin escribir todo desde cero. |
| **Razor** | Motor de vistas | Permite mezclar HTML con C# en las vistas (archivos `.cshtml`). |
| **Bootstrap** | Framework CSS | Hace que el sistema se vea bien en celulares, tablets y PC. |
| **LINQ** | Lenguaje de consultas integrado en C# | Se usa para filtrar y ordenar datos en los controladores (ej: `Where`, `OrderBy`). |

---

## 3. Cómo ejecutar el proyecto

### Requisitos

- .NET SDK 9.0 instalado.
- Navegador web.

### Paso a paso

```bash
# 1. Ir a la carpeta del proyecto
cd ~/Escritorio/tp-integrador

# 2. Iniciar el servidor
dotnet run --urls=http://localhost:5000
```

### Usuarios de prueba

| Email | Contraseña | Rol |
|---|---|---|
| `admin@admin.com` | `Admin123!` | Administrador |
| *(el que te registres)* | *(el que elijas)* | Usuario normal |

### Probar el sistema

1. Abrí `http://localhost:5000` en tu navegador.
2. Registrate como usuario nuevo.
3. Probá los ABM: **Clientes**, **Productos**.
4. Creá un **Nuevo Pedido**: buscá un producto por código (ej: `PROD001`), agregalo, confirmá.
5. Iniciá sesión como `admin@admin.com` para ver **Usuarios** y **Todos los Pedidos**.

---

## 4. Arquitectura MVC

MVC significa **Modelo-Vista-Controlador**. Es un patrón que separa la aplicación en 3 capas:

```
┌─────────────────────────────────────────────────────────┐
│                     NAVEGADOR                            │
│  (lo que ve el usuario: HTML + CSS + JS)                 │
└──────────┬──────────────────────────────────────────────┘
           │ HTTP Request (GET /Clientes)
           ▼
┌───────────────────┐        ┌──────────────────┐
│   CONTROLLER      │ ──────▶│     MODEL         │
│  (Controlador)    │ usa    │  (Modelo/Datos)   │
│                   │        │                   │
│  Recibe la request │        │  Cliente          │
│  Pregunta al Model │        │  Producto         │
│  Devuelve una View │        │  Pedido           │
└──────────┬────────┘        └──────────────────┘
           │ pasa datos
           ▼
┌───────────────────┐
│     VIEW          │
│   (Vista Razor)   │
│                   │
│  HTML + C#        │
│  Muestra los      │
│  datos al usuario  │
└───────────────────┘
```

### ¿Qué hace cada capa?

- **Model** (`Models/`): Define cómo son los datos. Ej: un `Cliente` tiene Nombre, Email, Teléfono.
- **Controller** (`Controllers/`): Atiende las peticiones del navegador, obtiene datos de la base y elige qué vista mostrar.
- **View** (`Views/`): Genera el HTML que ve el usuario. Usa Razor para mostrar datos con C#.

### Estructura de carpetas del proyecto

```
GestionDespacho/
├── Models/            # Clases que representan los datos
├── Data/              # DbContext (conexión a la base)
├── Controllers/       # Lógica de cada pantalla
├── Views/             # HTML con Razor
│   ├── Home/          # Página principal + Acerca de
│   ├── Clientes/      # ABM clientes
│   ├── Productos/     # ABM productos
│   ├── Direcciones/   # ABM direcciones
│   ├── Pedidos/       # Crear, listar, detalle de pedidos
│   ├── Usuarios/      # ABM usuarios (admin)
│   └── Shared/        # Layout, partials
├── wwwroot/           # Archivos estáticos: CSS, JS, imágenes
├── Migrations/        # Historial de cambios en la DB
├── Program.cs         # Punto de entrada de la aplicación
└── GestionDespacho.db # Base de datos SQLite (se crea sola)
```

---

## 5. Modelo de datos

### Diagrama entidad-relación

```
┌─────────────────┐       ┌─────────────────────┐
│     Cliente     │ 1───* │     Direccion        │
│─────────────────│       │─────────────────────│
│ Id (PK)         │       │ Id (PK)             │
│ Nombre          │       │ Calle               │
│ Email           │       │ Numero              │
│ Telefono        │       │ Ciudad              │
└────────┬────────┘       │ CodigoPostal        │
         │                │ ClienteId (FK) ─────┘
         │                └─────────────────────┘
         │ 1
         │
         │ *
┌────────┴────────┐       ┌──────────────────────┐
│     Pedido      │       │    DetallePedido      │
│─────────────────│ 1───* │──────────────────────│
│ Id (PK)         │       │ Id (PK)              │
│ ClienteId (FK)  │       │ PedidoId (FK)        │
│ UsuarioId (FK)  │       │ ProductoId (FK)      │
│ Fecha           │       │ Cantidad             │
│ Total           │       │ CostoUnitario        │
│ Estado          │       │ Subtotal             │
└────────┬────────┘       └──────────┬───────────┘
         │                           │
         │ *                         │ *
┌────────┴────────┐       ┌──────────┴───────────┐
│ ApplicationUser │       │      Producto         │
│  (Identity)     │       │──────────────────────│
│─────────────────│       │ Id (PK)              │
│ Id (PK)         │       │ Codigo (unique)      │
│ UserName        │       │ Descripcion          │
│ Email           │       │ PrecioUnitario       │
│ Nombre          │       │ Stock                │
└─────────────────┘       └──────────────────────┘
```

### Explicación de las relaciones

| Relación | Tipo | Significado |
|---|---|---|
| Cliente → Direccion | 1 a N | Un cliente puede tener varias direcciones. Cada dirección pertenece a un solo cliente. |
| Cliente → Pedido | 1 a N | Un cliente puede tener varios pedidos. |
| Pedido → DetallePedido | 1 a N | Un pedido tiene varios renglones (detalles). |
| DetallePedido → Producto | N a 1 | Cada renglón corresponde a un producto. |
| Pedido → ApplicationUser | N a 1 | Un pedido fue creado por un usuario. |
| ApplicationUser ↔ IdentityRole | N a M | Un usuario puede tener varios roles. |

### ¿Qué hace Entity Framework Core?

EF Core traduce las clases de C# a tablas de la base de datos automáticamente.

```csharp
// Clase en C# (Models/Cliente.cs)
public class Cliente
{
    public int Id { get; set; }           // → columna Id, clave primaria
    public string Nombre { get; set; }     // → columna Nombre
    public string Email { get; set; }      // → columna Email
}

// Se convierte a esta tabla SQL:
// CREATE TABLE Clientes (
//     Id INTEGER PRIMARY KEY AUTOINCREMENT,
//     Nombre TEXT NOT NULL,
//     Email TEXT NOT NULL
// );
```

### Migraciones

Una **migración** es un cambio en la estructura de la base de datos. Cada vez que modificamos los modelos (ej: agregamos una propiedad), ejecutamos:

```bash
dotnet ef migrations add NombreDelCambio
dotnet ef database update
```

Esto mantiene la base sincronizada con el código.

---

## 6. Recorrido del código

### 6.1 Program.cs — el punto de entrada

```csharp
var builder = WebApplication.CreateBuilder(args);
```

Crea el "constructor" de la aplicación. Acá configuramos todo.

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
```

Registra el `DbContext` (la conexión a la base). Le decimos: "usá SQLite, y la cadena de conexión está en `appsettings.json`".

```csharp
builder.Services.AddDefaultIdentity<ApplicationUser>(...)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
```

Agrega el sistema de login/registro de ASP.NET Core Identity. `AddRoles` habilita los roles (Administrador).

```csharp
builder.Services.AddSession(...);
```

Habilita la **sesión HTTP**. La usamos para guardar temporalmente los productos que el usuario va agregando al pedido antes de confirmarlo.

```csharp
app.UseAuthentication();
app.UseAuthorization();
```

Middleware de autenticación. Cada request que llega pasa por estos filtros para verificar si el usuario está logueado.

```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

Define la ruta por defecto. Si la URL es `/Clientes/Create`, llama al método `Create` del `ClientesController`. Si no hay nada, va a `Home/Index`.

### 6.2 ApplicationDbContext — la conexión con la base

Ubicación: `Data/ApplicationDbContext.cs`

```csharp
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
```

Hereda de `IdentityDbContext` porque usamos Identity. Esto ya incluye las tablas de usuarios, roles, etc.

```csharp
public DbSet<Cliente> Clientes => Set<Cliente>();
public DbSet<Producto> Productos => Set<Producto>();
public DbSet<Pedido> Pedidos => Set<Pedido>();
// ...
```

Cada `DbSet<T>` representa una tabla en la base de datos.

```csharp
builder.Entity<Producto>()
    .HasIndex(p => p.Codigo)
    .IsUnique();
```

Configura un **índice único** en la columna `Codigo` de Producto para que no se puedan repetir códigos.

### 6.3 Models — las entidades del dominio

`Models/Cliente.cs`:

```csharp
public class Cliente
{
    public int Id { get; set; }                            // PK, autoincremental
    [Required]                                             // Campo obligatorio
    [StringLength(100)]                                    // Máximo 100 caracteres
    public string Nombre { get; set; } = string.Empty;    // Inicializado vacío
    // ...
}
```

**Data Annotations** son etiquetas que le dicen a EF Core cómo crear la tabla y al navegador cómo validar el formulario.

`Models/Direccion.cs` — ejemplo de **clave foránea**:

```csharp
public int ClienteId { get; set; }                             // FK
[ForeignKey(nameof(ClienteId))]
public Cliente Cliente { get; set; } = null!;                  // Propiedad de navegación
```

`ClienteId` es la columna en la tabla. `Cliente` es la propiedad de navegación que permite acceder al cliente desde una dirección.

`Models/Pedido.cs` — ejemplo de **enumeración** y **colección**:

```csharp
public enum EstadoPedido { Pendiente, Confirmado }

public class Pedido
{
    public int Id { get; set; }
    public decimal Total { get; set; }
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
    public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
}
```

La colección `Detalles` contiene todos los renglones de ese pedido. EF Core la carga automáticamente con `.Include(p => p.Detalles)`.

`Models/PedidoItemTemp.cs` — un modelo temporal que **no se guarda en la base**:

```csharp
public class PedidoItemTemp
{
    public int ProductoId { get; set; }
    public string CodigoProducto { get; set; } = string.Empty;
    // ...
}
```

Esta clase solo existe en memoria (en la sesión del usuario) para armar el pedido antes de confirmarlo.

### 6.4 Controllers — la lógica de las pantallas

`Controllers/ClientesController.cs` — ejemplo de CRUD típico:

```csharp
[Authorize]                                          // Solo usuarios logueados
public class ClientesController : Controller
{
    private readonly ApplicationDbContext _context;   // Inyecta la base

    public ClientesController(ApplicationDbContext context)
    {
        _context = context;                          // Dependency Injection
    }

    public async Task<IActionResult> Index()         // GET /Clientes
    {
        return View(await _context.Clientes.ToListAsync());
    }

    public IActionResult Create()                    // GET /Clientes/Create
    {
        return View();
    }

    [HttpPost]                                       // POST /Clientes/Create
    [ValidateAntiForgeryToken]                       // Seguridad CSRF
    public async Task<IActionResult> Create(Cliente cliente) // Recibe el modelo
    {
        if (ModelState.IsValid)                      // Valida los [Required], etc
        {
            _context.Add(cliente);
            await _context.SaveChangesAsync();       // Guarda en DB
            return RedirectToAction(nameof(Index));  // Vuelve al listado
        }
        return View(cliente);                        // Si hay error, muestra el form
    }
}
```

Conceptos clave para entender:

| Concepto | Explicación |
|---|---|
| **`[Authorize]`** | Filtro que redirige al login si no hay sesión |
| **`async/await`** | Llamadas asincrónicas para no bloquear el servidor |
| **Dependency Injection** | El `_context` lo recibe el constructor automáticamente |
| **`ModelState.IsValid`** | Verifica que los datos enviados cumplan las validaciones |
| **`RedirectToAction`** | Envía al navegador una redirección a otra página |

`Controllers/PedidosController.cs` — el más importante del proyecto:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> AgregarProducto(string codigo, int cantidad)
{
    // Busca el producto por código (no por ID)
    var producto = await _context.Productos
        .FirstOrDefaultAsync(p => p.Codigo == codigo && p.Activo);

    if (producto == null)
    {
        TempData["Error"] = $"Producto con código '{codigo}' no encontrado.";
        return RedirectToAction(nameof(Create));
    }

    // Recupera el carrito de la sesión
    var cart = GetCart();

    // Si el producto ya está, suma la cantidad
    var existente = cart.FirstOrDefault(i => i.ProductoId == producto.Id);
    if (existente != null)
        existente.Cantidad += cantidad;
    else
        cart.Add(new PedidoItemTemp { ... });

    // Guarda el carrito actualizado en la sesión
    SaveCart(cart);

    return RedirectToAction(nameof(Create));
}
```

Flujo del carrito:
1. `GetCart()` → lee JSON de la sesión → lo convierte a lista de objetos
2. Modifica la lista
3. `SaveCart()` → convierte la lista a JSON → lo guarda en la sesión
4. Al confirmar: se toman los datos de la sesión y se guardan en la base (`Pedido` + `DetallePedido`)
5. `ClearCart()` → limpia la sesión

### 6.5 Views — el HTML dinámico con Razor

`Views/Clientes/Index.cshtml`:

```html
@model IEnumerable<Cliente>   ← El tipo de dato que recibe la vista

<h1>Clientes</h1>

<table class="table table-striped">
    <thead>
        <tr>
            <th>@Html.DisplayNameFor(m => m.Nombre)</th>  ← Título desde el modelo
            <th>Acciones</th>
        </tr>
    </thead>
    <tbody>
        @foreach (var item in Model)   ← Código C# dentro de HTML
        {
            <tr>
                <td>@item.Nombre</td>  ← Muestra el valor
                <td>
                    <a asp-action="Edit" asp-route-id="@item.Id">Editar</a>
                </td>
            </tr>
        }
    </tbody>
</table>
```

**Tag Helpers** (`asp-action`, `asp-route-id`): son atributos HTML que Razor interpreta para generar URLs correctas automáticamente.

`Views/Pedidos/Create.cshtml` — el formulario de pedido:

```html
<form asp-action="AgregarProducto" method="post">
    <input type="text" name="codigo" placeholder="Código" required />
    <input type="number" name="cantidad" value="1" min="1" />
    <button type="submit">Agregar</button>
</form>
```

Al hacer submit, el navegador envía `codigo` y `cantidad` al método `AgregarProducto` del `PedidosController`. Después de procesar, redirige de vuelta al `Create` donde se ve la tabla actualizada (con el carrito que está en sesión).

### 6.6 Layout y parciales — estructura común

`Views/Shared/_Layout.cshtml` define el **esqueleto** de todas las páginas:

```html
<html>
<head>...</head>
<body>
    <nav>           ← Barra de navegación con links a cada sección
        @if (User.IsInRole("Administrador"))
        {
            ...      ← Menú de administración solo para admin
        }
    </nav>
    <main>
        @RenderBody()   ← Aquí se inserta el contenido de cada página
    </main>
    <footer>...</footer>
</body>
</html>
```

`Views/Shared/_LoginPartial.cshtml` muestra el nombre del usuario y el botón de cerrar sesión.

`Views/Pedidos/_TablaPedido.cshtml` es una **vista parcial**: un fragmento que se reutiliza para mostrar la tabla del carrito.

```html
@model List<PedidoItemTemp>

@if (Model.Count == 0)
{
    <p>No hay productos agregados.</p>
}
else
{
    <table>
        @foreach (var item in Model) { ... }
    </table>
}
```

Se renderiza desde el `Create.cshtml` con: `<partial name="_TablaPedido" model="ViewBag.Items" />`.

---

## 7. Flujo completo: creación de un pedido

Este es el **corazón del TP**. Paso a paso:

### Paso 1: Login

```
Usuario → [Login] → Identity verifica email/password → genera cookie de sesión
```

### Paso 2: Navegar a Nuevo Pedido

```
Usuario → click "Nuevo Pedido" → GET /Pedidos/Create
```

El controlador ejecuta `Create()`:
- Lista clientes activos → `ViewBag.Clientes`
- Recupera el carrito de la sesión → `ViewBag.Items`

### Paso 3: Agregar productos

```
Usuario → escribe "PROD001" en input código → click "Agregar" → POST /Pedidos/AgregarProducto
```

1. El controlador busca el producto por código en la base
2. Si no existe → muestra error
3. Si existe → lo agrega al carrito en sesión (o suma cantidad si ya está)
4. Redirige a `Create()` → la tabla del carrito se actualiza

### Paso 4: Quitar productos (opcional)

```
Usuario → click "Quitar" → POST /Pedidos/QuitarProducto
```

1. El controlador recibe el `productoId`
2. Lo elimina del carrito en sesión
3. Redirige a `Create()` → la tabla se actualiza

### Paso 5: Confirmar pedido

```
Usuario → selecciona cliente → click "Confirmar Pedido" → POST /Pedidos/Confirmar
```

1. Valida que haya cliente y productos
2. Obtiene el `UserId` del usuario logueado
3. Crea un nuevo `Pedido` con `Estado = Confirmado`
4. Crea un `DetallePedido` por cada item del carrito
5. Guarda todo en la base (se guardan los precios en el momento = "snapshot")
6. Limpia el carrito de la sesión
7. Redirige al `Details` del pedido recién creado

### Paso 6: Ver detalle

```
Usuario → redirigido a GET /Pedidos/Details/1 → ve el pedido en solo lectura
```

La vista `Details.cshtml` muestra:
- Datos del pedido (cliente, usuario, fecha, estado)
- Tabla con los renglones (código, descripción, cantidad, costo, subtotal)
- Total general

No tiene botones de edición. Es **solo lectura** porque ya está confirmado.

---

## 8. Preguntas frecuentes para la defensa

### ¿Qué es MVC?

Es un patrón de diseño que separa la aplicación en 3 partes:
- **Model**: los datos (Clientes, Productos, Pedidos)
- **View**: la interfaz que ve el usuario (HTML con Razor)
- **Controller**: la lógica que conecta el Model con la View

Ventaja: cada parte se puede modificar sin afectar a las otras.

### ¿Qué es Dependency Injection?

Es cuando el sistema crea automáticamente los objetos que necesita un controlador. En vez de hacer `new ApplicationDbContext(...)`, lo recibimos por constructor:

```csharp
public ClientesController(ApplicationDbContext context)
```

El sistema se encarga de crear el `context` y pasárselo al controlador.

### ¿Cómo funciona [Authorize]?

Es un **filtro** que se ejecuta antes de entrar al controlador. Si el usuario no está logueado, lo redirige al login automáticamente.

```csharp
[Authorize]                          → cualquier usuario logueado
[Authorize(Roles = "Administrador")] → solo usuarios con ese rol
```

### ¿Qué es Entity Framework Core?

Es un **ORM** (Object-Relational Mapping). Traduce objetos de C# a consultas SQL automáticamente.

```csharp
_context.Clientes.Where(c => c.Activo).ToListAsync()
// Se traduce a:
// SELECT * FROM Clientes WHERE Activo = 1
```

### ¿Por qué SQLite y no SQL Server?

- SQLite no necesita instalación ni configuración.
- La base es un solo archivo (`GestionDespacho.db`).
- Si luego se quiere usar SQL Server, solo se cambia la cadena de conexión y el *provider* en `Program.cs`.
- Entity Framework Core abstrae el motor: el código es el mismo.

### ¿Qué es una migración?

Es un archivo generado por EF Core que describe cambios en la estructura de la base de datos.

```bash
dotnet ef migrations add AgregarTelefonoACliente
```

Crea un archivo con las instrucciones SQL necesarias. Luego se aplican con:

```bash
dotnet ef database update
```

### ¿Qué son los Data Annotations?

Son atributos de C# que agregan reglas a las propiedades del modelo:

```csharp
[Required]         → campo obligatorio
[StringLength(100)] → máximo 100 caracteres
[EmailAddress]     → debe ser un email válido
[DataType(DataType.Currency)] → formato de moneda
```

El framework las usa para:
1. Crear la columna en la base de datos (TEXT, NOT NULL, etc.)
2. Validar el formulario en el navegador y en el servidor

### ¿Para qué sirve la sesión (Session)?

La sesión permite guardar datos **entre distintas requests del mismo usuario**.

En este TP la usamos para el **carrito de compras**: los productos que se agregan al pedido se guardan en la sesión hasta que se confirma el pedido.

### ¿Qué es LINQ?

Es una forma de escribir consultas dentro de C#:

```csharp
var productosCaros = _context.Productos
    .Where(p => p.PrecioUnitario > 100)
    .OrderBy(p => p.Descripcion)
    .ToListAsync();
```

EF Core convierte esto a SQL automáticamente.

### ¿Cómo se relacionan las tablas?

Con **claves foráneas** (ForeignKey). En C# se representan con:

```csharp
public int ClienteId { get; set; }                              // columna FK
[ForeignKey(nameof(ClienteId))]
public Cliente Cliente { get; set; } = null!;                   // navegación
```

EF Core detecta automáticamente la relación y crea la FK en la base de datos.

### ¿Qué significa ABM?

**A**lta, **B**aja, **M**odificación. Son las 4 operaciones básicas:
- **Create** (Alta): agregar un nuevo registro
- **Read** (Lectura): listar o ver detalle
- **Update** (Modificación): editar un registro
- **Delete** (Baja): eliminar un registro

Se implementan como acciones CRUD en el controlador (Create, Read, Update, Delete).

---

## Créditos

Proyecto desarrollado para la cátedra Programación III.

**Tecnologías:** ASP.NET Core MVC, Entity Framework Core, SQLite, ASP.NET Core Identity, Bootstrap, Razor.
