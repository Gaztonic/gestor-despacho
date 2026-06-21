using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionDespacho.Data;
using GestionDespacho.Models;

namespace GestionDespacho.Controllers;

[Authorize]
public class DireccionesController : Controller
{
    private readonly ApplicationDbContext _context;

    public DireccionesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? clienteId)
    {
        IQueryable<Direccion> direcciones = _context.Direcciones
            .Include(d => d.Cliente)
            .AsQueryable();

        if (clienteId.HasValue)
        {
            direcciones = direcciones.Where(d => d.ClienteId == clienteId.Value);
        }

        List<Direccion> resultado = await direcciones.ToListAsync();
        return View(resultado);
    }

    public async Task<IActionResult> Create(int? clienteId)
    {
        List<Cliente> clientes = await _context.Clientes.ToListAsync();
        ViewBag.Clientes = clientes;

        if (clienteId.HasValue)
        {
            ViewBag.ClienteSeleccionado = clienteId.Value;
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Direccion direccion)
    {
        if (ModelState.IsValid)
        {
            _context.Add(direccion);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        List<Cliente> clientes = await _context.Clientes.ToListAsync();
        ViewBag.Clientes = clientes;
        return View(direccion);
    }

    public async Task<IActionResult> Edit(int id)
    {
        Direccion direccion = await _context.Direcciones.FindAsync(id);
        if (direccion == null) return NotFound();

        List<Cliente> clientes = await _context.Clientes.ToListAsync();
        ViewBag.Clientes = clientes;
        return View(direccion);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Direccion direccion)
    {
        if (id != direccion.Id) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(direccion);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        List<Cliente> clientes = await _context.Clientes.ToListAsync();
        ViewBag.Clientes = clientes;
        return View(direccion);
    }

    public async Task<IActionResult> Delete(int id)
    {
        Direccion direccion = await _context.Direcciones
            .Include(d => d.Cliente)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (direccion == null) return NotFound();
        return View(direccion);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        Direccion direccion = await _context.Direcciones.FindAsync(id);
        if (direccion != null)
        {
            _context.Direcciones.Remove(direccion);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }
}
