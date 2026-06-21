using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDespacho.Models;

// CarritoItem representa un producto agregado temporalmente al pedido
// mientras el usuario lo está armando. No se persiste como pedido real
// hasta que se confirma. Se guarda en la tabla CarritoItems de la DB.
public class CarritoItem
{
    public int Id { get; set; }

    // UsuarioId vincula el item al usuario logueado que está armando el pedido.
    // Cada usuario tiene su propio carrito independiente.
    [Required]
    public string UsuarioId { get; set; } = string.Empty;

    public int ProductoId { get; set; }

    // Se copian Codigo y Descripcion al momento de agregar el producto
    // para mantener el valor aunque el producto se modifique después.
    [Required]
    [StringLength(50)]
    public string CodigoProducto { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string DescripcionProducto { get; set; } = string.Empty;

    [Required]
    public int Cantidad { get; set; }

    [Required]
    [DataType(DataType.Currency)]
    public decimal CostoUnitario { get; set; }

    // Subtotal se calcula como cantidad * costo unitario (propiedad de solo lectura).
    [DataType(DataType.Currency)]
    public decimal Subtotal => Cantidad * CostoUnitario;
}
