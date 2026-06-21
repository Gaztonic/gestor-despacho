using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDespacho.Models;

public class Direccion
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Calle { get; set; } = string.Empty;

    [StringLength(20)]
    public string Numero { get; set; } = string.Empty;

    [StringLength(100)]
    public string Ciudad { get; set; } = string.Empty;

    [StringLength(20)]
    public string CodigoPostal { get; set; } = string.Empty;

    // ClienteId es la clave foránea que vincula la dirección con su cliente.
    public int ClienteId { get; set; }

    // Propiedad de navegación: permite acceder al cliente desde la dirección.
    // EF Core carga automáticamente este objeto cuando se usa .Include().
    [ForeignKey(nameof(ClienteId))]
    public Cliente Cliente { get; set; }
}
