using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionDespacho.Models;

// ViewModel: un modelo diseñado específicamente para la vista Create de Pedidos.
// Contiene exactamente los datos que la vista necesita, en lugar de usar ViewBag.
public class PedidoCreateViewModel
{
    // Lista de clientes activos para el dropdown. Se usa SelectListItem
    // que es el tipo estándar de ASP.NET Core para elementos de <select>.
    public List<SelectListItem> Clientes { get; set; } = new List<SelectListItem>();

    // Items del carrito del usuario actual. Se cargan desde la tabla CarritoItems.
    public List<CarritoItem> Items { get; set; } = new List<CarritoItem>();
}
