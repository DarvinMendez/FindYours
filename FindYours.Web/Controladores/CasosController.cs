using FindYours.Web.Datos;
using FindYours.Web.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindYours.Web.Controladores;

public class CasosController : Controller
{
    private readonly FindYoursDbContext _contexto;
    private readonly UserManager<UsuarioAplicacion> _usuarios;

    public CasosController(FindYoursDbContext contexto, UserManager<UsuarioAplicacion> usuarios)
    {
        _contexto = contexto;
        _usuarios = usuarios;
    }

    public async Task<IActionResult> Index(string? buscar, string? provincia)
    {
        var casosActivos = _contexto.CasosPersonasDesaparecidas
            .AsNoTracking()
            .Where(c => c.Aprobado && c.Estado == "En búsqueda");

        ViewBag.TotalCasosActivos = await casosActivos.CountAsync();

        ViewBag.UltimaPublicacion = await casosActivos
            .OrderByDescending(c => c.FechaPublicacion)
            .Select(c => (DateTime?)c.FechaPublicacion)
            .FirstOrDefaultAsync();

        var consulta = casosActivos;

        if (!string.IsNullOrWhiteSpace(buscar))
            consulta = consulta.Where(c => c.NombreCompleto.Contains(buscar));

        if (!string.IsNullOrWhiteSpace(provincia))
            consulta = consulta.Where(c => c.Provincia.Contains(provincia));

        ViewBag.Buscar = buscar;
        ViewBag.Provincia = provincia;

        var casos = await consulta
            .OrderByDescending(c => c.FechaPublicacion)
            .ToListAsync();

        return View(casos);
    }
    public async Task<IActionResult> Detalles(int? id)
    {
        if (id == null) return NotFound();
        var caso = await _contexto.CasosPersonasDesaparecidas
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.Aprobado);

        if (caso == null) return NotFound();
        return View(caso);
    }

    [Authorize]
    public IActionResult Crear() => View();

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CasoPersonaDesaparecida caso)
    {
        if (!ModelState.IsValid) return View(caso);

        caso.UsuarioResponsableId = _usuarios.GetUserId(User)!;
        caso.FechaPublicacion = DateTime.UtcNow;
        caso.Aprobado = false;
        caso.Estado = "En búsqueda";

        _contexto.Add(caso);
        await _contexto.SaveChangesAsync();

        TempData["Mensaje"] = "La publicación se envió para revisión antes de aparecer en el listado.";
        return RedirectToAction(nameof(MisPublicaciones));
    }

    [Authorize]
    public async Task<IActionResult> MisPublicaciones()
    {
        var usuarioId = _usuarios.GetUserId(User);
        var casos = await _contexto.CasosPersonasDesaparecidas
            .Where(c => c.UsuarioResponsableId == usuarioId)
            .OrderByDescending(c => c.FechaPublicacion)
            .ToListAsync();

        return View(casos);
    }

    [Authorize]
    public async Task<IActionResult> Editar(int? id)
    {
        if (id == null) return NotFound();

        var usuarioId = _usuarios.GetUserId(User);
        var caso = await _contexto.CasosPersonasDesaparecidas
            .FirstOrDefaultAsync(c => c.Id == id && c.UsuarioResponsableId == usuarioId);

        if (caso == null) return NotFound();
        return View(caso);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, CasoPersonaDesaparecida datos)
    {
        if (id != datos.Id) return NotFound();

        var usuarioId = _usuarios.GetUserId(User);
        var caso = await _contexto.CasosPersonasDesaparecidas
            .FirstOrDefaultAsync(c => c.Id == id && c.UsuarioResponsableId == usuarioId);

        if (caso == null) return NotFound();
        if (!ModelState.IsValid) return View(datos);

        caso.NombreCompleto = datos.NombreCompleto;
        caso.Edad = datos.Edad;
        caso.Sexo = datos.Sexo;
        caso.Descripcion = datos.Descripcion;
        caso.Provincia = datos.Provincia;
        caso.Municipio = datos.Municipio;
        caso.ZonaAproximada = datos.ZonaAproximada;
        caso.FechaUltimaVez = datos.FechaUltimaVez;
        caso.InformacionAdicional = datos.InformacionAdicional;
        caso.Aprobado = false;

        await _contexto.SaveChangesAsync();
        TempData["Mensaje"] = "Los cambios se guardaron y la publicación volvió a quedar pendiente de revisión.";
        return RedirectToAction(nameof(MisPublicaciones));
    }

    [Authorize]
    public async Task<IActionResult> Eliminar(int? id)
    {
        if (id == null) return NotFound();
        var usuarioId = _usuarios.GetUserId(User);
        var caso = await _contexto.CasosPersonasDesaparecidas
            .FirstOrDefaultAsync(c => c.Id == id && c.UsuarioResponsableId == usuarioId);

        if (caso == null) return NotFound();
        return View(caso);
    }

    [HttpPost, ActionName("Eliminar")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarConfirmado(int id)
    {
        var usuarioId = _usuarios.GetUserId(User);
        var caso = await _contexto.CasosPersonasDesaparecidas
            .FirstOrDefaultAsync(c => c.Id == id && c.UsuarioResponsableId == usuarioId);

        if (caso == null) return NotFound();
        _contexto.Remove(caso);
        await _contexto.SaveChangesAsync();
        return RedirectToAction(nameof(MisPublicaciones));
    }
}
