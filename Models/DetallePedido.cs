using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDespacho.Models;

// DetallePedido representa un renglón individual dentro de un pedido.
// Cada detalle corresponde a un producto con su cantidad y precio.
public class DetallePedido
{
    public int Id { get; set; }

    // Clave foránea al pedido al que pertenece este detalle.
    public int PedidoId { get; set; }

    [ForeignKey(nameof(PedidoId))]
    public Pedido Pedido { get; set; }

    public int ProductoId { get; set; }

    // Propiedad de navegación al producto. Se carga con .ThenInclude().
    [ForeignKey(nameof(ProductoId))]
    public Producto Producto { get; set; }

    [Required]
    public int Cantidad { get; set; }

    // CostoUnitario guarda el precio del producto al momento de la compra
    // (snapshot), para que no cambie aunque el precio del producto se actualice.
    [Required]
    [DataType(DataType.Currency)]
    public decimal CostoUnitario { get; set; }

    [DataType(DataType.Currency)]
    public decimal Subtotal { get; set; }
}
