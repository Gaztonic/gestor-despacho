using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GestionDespacho.Data;
using GestionDespacho.Models;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Configura Entity Framework Core con SQLite.
// SQLite es un motor de base de datos embebido (sin servidor).
// La cadena de conexión está en appsettings.json.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Agrega ASP.NET Core Identity con roles para el login y registro de usuarios.
// AddRoles habilita el sistema de roles (Administrador, Usuario, etc.).
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

WebApplication app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Seed: crea el rol Administrador y el usuario admin si no existen.
// Se ejecuta al iniciar la aplicación por primera vez.
using (IServiceScope scope = app.Services.CreateScope())
{
    IServiceProvider sp = scope.ServiceProvider;
    ApplicationDbContext db = sp.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    RoleManager<IdentityRole> roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();

    if (!await roleManager.RoleExistsAsync("Administrador"))
    {
        await roleManager.CreateAsync(new IdentityRole("Administrador"));
    }

    UserManager<ApplicationUser> userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

    if (await userManager.FindByEmailAsync("admin@admin.com") == null)
    {
        ApplicationUser admin = new ApplicationUser
        {
            UserName = "admin@admin.com",
            Email = "admin@admin.com",
            Nombre = "Administrador"
        };

        IdentityResult result = await userManager.CreateAsync(admin, "Admin123!");

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Administrador");
        }
    }
}

app.Run();
