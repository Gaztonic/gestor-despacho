using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionDespacho.Models;

namespace GestionDespacho.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuariosController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    // UserManager y RoleManager son las clases oficiales de ASP.NET Core Identity
    // para gestionar usuarios y roles. Son inyectadas automáticamente.
    public UsuariosController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        List<ApplicationUser> users = await _userManager.Users.ToListAsync();

        // Diccionario que asocia cada usuario con sus roles.
        // Se usa en la vista para mostrar los roles de cada usuario.
        Dictionary<string, IList<string>> userRoles = new Dictionary<string, IList<string>>();

        foreach (ApplicationUser user in users)
        {
            userRoles[user.Id] = await _userManager.GetRolesAsync(user);
        }

        ViewBag.UserRoles = userRoles;
        return View(users);
    }

    public IActionResult Create()
    {
        List<IdentityRole> roles = _roleManager.Roles.ToList();
        ViewBag.Roles = roles;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string email, string password, string nombre, string rol)
    {
        ApplicationUser user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            Nombre = nombre
        };

        IdentityResult result = await _userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(rol))
                await _userManager.AddToRoleAsync(user, rol);

            return RedirectToAction("Index");
        }

        foreach (IdentityError error in result.Errors)
            ModelState.AddModelError("", error.Description);

        List<IdentityRole> roles = _roleManager.Roles.ToList();
        ViewBag.Roles = roles;
        return View();
    }

    public async Task<IActionResult> Edit(string id)
    {
        if (id == null) return NotFound();

        ApplicationUser user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        List<IdentityRole> roles = _roleManager.Roles.ToList();
        ViewBag.Roles = roles;
        ViewBag.UserRole = (await _userManager.GetRolesAsync(user)).FirstOrDefault();

        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, string email, string nombre, string rol)
    {
        ApplicationUser user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        user.Email = email;
        user.UserName = email;
        user.Nombre = nombre;

        IdentityResult result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
        {
            // Primero elimina todos los roles actuales, luego asigna el nuevo rol.
            // Esto evita que se acumulen roles al editar múltiples veces.
            IList<string> currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            if (!string.IsNullOrEmpty(rol))
                await _userManager.AddToRoleAsync(user, rol);

            return RedirectToAction("Index");
        }

        foreach (IdentityError error in result.Errors)
            ModelState.AddModelError("", error.Description);

        List<IdentityRole> roles = _roleManager.Roles.ToList();
        ViewBag.Roles = roles;
        return View(user);
    }

    public async Task<IActionResult> Delete(string id)
    {
        if (id == null) return NotFound();

        ApplicationUser user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        ViewBag.UserRole = (await _userManager.GetRolesAsync(user)).FirstOrDefault();
        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        // Evita que el administrador se elimine a sí mismo.
        ApplicationUser currentUser = await _userManager.GetUserAsync(User);
        if (currentUser?.Id == id)
        {
            TempData["Error"] = "No puede eliminarse a sí mismo.";
            return RedirectToAction("Index");
        }

        ApplicationUser user = await _userManager.FindByIdAsync(id);
        if (user != null)
        {
            await _userManager.DeleteAsync(user);
        }

        return RedirectToAction("Index");
    }
}
