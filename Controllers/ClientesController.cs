using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionDespacho.Data;
using GestionDespacho.Models;

namespace GestionDespacho.Controllers;

[Authorize]
public class ClientesController : Controller
{
    private readonly ApplicationDbContext _context;

    // Dependency Injection: el contexto de la base de datos se recibe por constructor.
    // ASP.NET Core lo crea automáticamente y lo pasa al controlador.
    public ClientesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Index: lista todos los clientes con los datos principales.
    // ToListAsync ejecuta la consulta SQL contra la base de datos.
    public async Task<IActionResult> Index()
    {
        List<Cliente> clientes = await _context.Clientes.ToListAsync();
        return View(clientes);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cliente cliente)
    {
        if (ModelState.IsValid)
        {
            _context.Add(cliente);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        return View(cliente);
    }

    // Edit: busca el cliente por ID. Si no existe, devuelve NotFound (404).
    public async Task<IActionResult> Edit(int id)
    {
        Cliente cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null) return NotFound();
        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cliente cliente)
    {
        if (id != cliente.Id) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(cliente);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        return View(cliente);
    }

    public async Task<IActionResult> Delete(int id)
    {
        Cliente cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
        if (cliente == null) return NotFound();
        return View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        Cliente cliente = await _context.Clientes.FindAsync(id);
        if (cliente != null)
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }
}
