using Microsoft.AspNetCore.Identity;

namespace GestionDespacho.Models;

// ApplicationUser extiende IdentityUser con propiedades adicionales.
// IdentityUser ya tiene Id, UserName, Email, PasswordHash, etc.
// Acá agregamos Nombre para tener un dato más descriptivo del usuario.
public class ApplicationUser : IdentityUser
{
    public string Nombre { get; set; } = string.Empty;
}
