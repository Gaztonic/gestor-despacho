using System.ComponentModel.DataAnnotations;

namespace GestionDespacho.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    public string Telefono { get; set; } = string.Empty;

    // Activo indica si el cliente está habilitado. Los clientes inactivos
    // no aparecen en el dropdown de pedidos para evitar selección errónea.
    public bool Activo { get; set; } = true;

    // Colecciones de navegación: EF Core las completa automáticamente.
    // Representan las relaciones "un cliente tiene muchas direcciones/pedidos".
    public ICollection<Direccion> Direcciones { get; set; } = new List<Direccion>();
    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
