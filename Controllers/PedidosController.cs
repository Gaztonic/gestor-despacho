using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionDespacho.Data;
using GestionDespacho.Models;

namespace GestionDespacho.Controllers;

[Authorize]
public class PedidosController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    // UserManager se inyecta para obtener el usuario logueado actual.
    // Es el método recomendado por Identity en vez de usar Claims directamente.
    public PedidosController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Index: lista los pedidos del usuario logueado (no incluye detalles, solo vista general).
    public async Task<IActionResult> Index()
    {
        ApplicationUser usuario = await _userManager.GetUserAsync(User);
        if (usuario == null) return Challenge();

        List<Pedido> pedidos = await _context.Pedidos
            .Include(p => p.Cliente)
            .Where(p => p.UsuarioId == usuario.Id)
            .OrderByDescending(p => p.Fecha)
            .ToListAsync();

        return View(pedidos);
    }

    // Create: página principal para armar un nuevo pedido.
    // Muestra el formulario de selección de cliente, carga de productos y carrito actual.
    public async Task<IActionResult> Create()
    {
        ApplicationUser usuario = await _userManager.GetUserAsync(User);
        if (usuario == null) return Challenge();

        // Se construye el ViewModel con los datos que necesita la vista.
        PedidoCreateViewModel viewModel = new PedidoCreateViewModel
        {
            // SelectListItem es el tipo estándar de ASP.NET Core para dropdowns.
            Clientes = await _context.Clientes
                .Where(c => c.Activo)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nombre })
                .ToListAsync(),

            // Items del carrito del usuario actual, cargados desde la tabla CarritoItems.
            Items = await _context.CarritoItems
                .Where(i => i.UsuarioId == usuario.Id)
                .ToListAsync()
        };

        return View(viewModel);
    }

    // AgregarProducto: busca el producto por código y lo agrega al carrito en DB.
    // Si el producto ya está en el carrito, suma la cantidad existente.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarProducto(string codigo, int cantidad)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            TempData["Error"] = "Debe ingresar un código de producto.";
            return RedirectToAction("Create");
        }

        // Busca el producto por código (no por ID, como pide el TP).
        Producto producto = await _context.Productos
            .FirstOrDefaultAsync(p => p.Codigo == codigo && p.Activo);

        if (producto == null)
        {
            TempData["Error"] = $"Producto con código '{codigo}' no encontrado.";
            return RedirectToAction("Create");
        }

        if (cantidad < 1) cantidad = 1;

        ApplicationUser usuario = await _userManager.GetUserAsync(User);
        if (usuario == null) return Challenge();

        // Verifica si el producto ya está en el carrito del usuario actual.
        // Si ya existe, actualiza la cantidad y el subtotal se recalcula automáticamente.
        CarritoItem existente = await _context.CarritoItems
            .FirstOrDefaultAsync(i => i.UsuarioId == usuario.Id && i.ProductoId == producto.Id);

        if (existente != null)
        {
            existente.Cantidad += cantidad;
        }
        else
        {
            // Crea un nuevo item en el carrito con los datos actuales del producto.
            CarritoItem nuevoItem = new CarritoItem
            {
                UsuarioId = usuario.Id,
                ProductoId = producto.Id,
                CodigoProducto = producto.Codigo,
                DescripcionProducto = producto.Descripcion,
                Cantidad = cantidad,
                CostoUnitario = producto.PrecioUnitario
            };

            _context.CarritoItems.Add(nuevoItem);
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = $"Producto '{producto.Codigo}' agregado al carrito.";
        return RedirectToAction("Create");
    }

    // QuitarProducto: elimina un producto del carrito del usuario actual.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuitarProducto(int productoId)
    {
        ApplicationUser usuario = await _userManager.GetUserAsync(User);
        if (usuario == null) return Challenge();

        CarritoItem item = await _context.CarritoItems
            .FirstOrDefaultAsync(i => i.UsuarioId == usuario.Id && i.ProductoId == productoId);

        if (item != null)
        {
            _context.CarritoItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Create");
    }

    // Confirmar: convierte los items del carrito en un pedido definitivo.
    // Crea el encabezado Pedido + los DetallePedido, y limpia el carrito.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirmar(int clienteId)
    {
        ApplicationUser usuario = await _userManager.GetUserAsync(User);
        if (usuario == null) return Challenge();

        // Recupera todos los items del carrito del usuario actual.
        List<CarritoItem> cart = await _context.CarritoItems
            .Where(i => i.UsuarioId == usuario.Id)
            .ToListAsync();

        if (clienteId == 0 || cart.Count == 0)
        {
            TempData["Error"] = "Debe seleccionar un cliente y agregar al menos un producto.";
            return RedirectToAction("Create");
        }

        // Crea el pedido con los datos del cliente y el total calculado del carrito.
        Pedido pedido = new Pedido
        {
            ClienteId = clienteId,
            UsuarioId = usuario.Id,
            Fecha = DateTime.UtcNow,
            Total = cart.Sum(i => i.Subtotal),
            Estado = EstadoPedido.Confirmado
        };

        // Por cada item del carrito, crea un DetallePedido.
        // Esto guarda los precios actuales como snapshot inmodificable.
        foreach (CarritoItem item in cart)
        {
            pedido.Detalles.Add(new DetallePedido
            {
                ProductoId = item.ProductoId,
                Cantidad = item.Cantidad,
                CostoUnitario = item.CostoUnitario,
                Subtotal = item.Subtotal
            });
        }

        _context.Pedidos.Add(pedido);

        // Limpia el carrito del usuario después de confirmar el pedido.
        _context.CarritoItems.RemoveRange(cart);

        // Un solo SaveChangesAsync asegura que todo se guarda en una transacción atómica.
        await _context.SaveChangesAsync();

        TempData["Success"] = "Pedido confirmado exitosamente.";
        return RedirectToAction("Details", new { id = pedido.Id });
    }

    // Details: muestra los datos completos de un pedido (solo lectura, ya confirmado).
    public async Task<IActionResult> Details(int id)
    {
        Pedido pedido = await _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Usuario)
            .Include(p => p.Detalles)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido == null) return NotFound();

        return View(pedido);
    }

    // AdminIndex: lista TODOS los pedidos del sistema, con filtro por nombre de usuario.
    // Solo accesible por usuarios con rol Administrador.
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> AdminIndex(string search)
    {
        // Se usa IQueryable para construir la consulta dinámicamente
        // según si hay filtro de búsqueda o no.
        IQueryable<Pedido> pedidos = _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Usuario)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            pedidos = pedidos.Where(p => p.Usuario.UserName.Contains(search));
        }

        ViewBag.Search = search;
        List<Pedido> resultado = await pedidos.OrderByDescending(p => p.Fecha).ToListAsync();
        return View(resultado);
    }

    // AdminDetails: igual que Details pero accesible desde el panel de administración.
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> AdminDetails(int id)
    {
        Pedido pedido = await _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Usuario)
            .Include(p => p.Detalles)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido == null) return NotFound();

        return View("Details", pedido);
    }
}
