using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDespacho.Models;

// EstadoPedido es una enumeración: solo puede ser Pendiente o Confirmado.
// Al confirmar el pedido, se bloquea la edición cambiando el estado.
public enum EstadoPedido
{
    Pendiente,
    Confirmado
}

public class Pedido
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    // Propiedad de navegación al cliente asociado a este pedido.
    [ForeignKey(nameof(ClienteId))]
    public Cliente Cliente { get; set; }

    [Required]
    public string UsuarioId { get; set; } = string.Empty;

    // Propiedad de navegación al usuario que creó el pedido.
    [ForeignKey(nameof(UsuarioId))]
    public ApplicationUser Usuario { get; set; }

    // Fecha en UTC. Al mostrar se convierte a hora local con .ToLocalTime().
    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    [DataType(DataType.Currency)]
    public decimal Total { get; set; }

    // Estado del pedido: Pendiente (en edición) o Confirmado (bloqueado).
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;

    // Colección de detalles: cada renglón del pedido.
    // Se carga con .Include(p => p.Detalles).ThenInclude(d => d.Producto).
    public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
}
