using System.ComponentModel.DataAnnotations;

namespace GestionDespacho.Models;

public class Producto
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Currency)]
    public decimal PrecioUnitario { get; set; }

    public int Stock { get; set; } = 0;

    public bool Activo { get; set; } = true;
}
