using FindYours.Web.Modelos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace FindYours.Web.Controladores;

public class CuentaController : Controller
{
    private readonly UserManager<UsuarioAplicacion> _usuarios;
    private readonly SignInManager<UsuarioAplicacion> _sesion;

    public CuentaController(UserManager<UsuarioAplicacion> usuarios, SignInManager<UsuarioAplicacion> sesion)
    {
        _usuarios = usuarios;
        _sesion = sesion;
    }

    [HttpGet]
    public IActionResult Registrar() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar(RegistroViewModel modelo)
    {
        if (!ModelState.IsValid) return View(modelo);

        var usuario = new UsuarioAplicacion
        {
            UserName = modelo.Correo,
            Email = modelo.Correo,
            NombreCompleto = modelo.NombreCompleto
        };

        var resultado = await _usuarios.CreateAsync(usuario, modelo.Contrasena);
        if (resultado.Succeeded)
        {
            await _sesion.SignInAsync(usuario, false);
            return RedirectToAction("Index", "Casos");
        }

        foreach (var error in resultado.Errors)
            ModelState.AddModelError(string.Empty, error.Description);

        return View(modelo);
    }

    [HttpGet]
    public IActionResult IniciarSesion() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> IniciarSesion(IniciarSesionViewModel modelo)
    {
        if (!ModelState.IsValid) return View(modelo);

        var resultado = await _sesion.PasswordSignInAsync(
            modelo.Correo, modelo.Contrasena, modelo.Recordarme, true);

        if (resultado.Succeeded)
            return RedirectToAction("Index", "Casos");

        ModelState.AddModelError(string.Empty, "El correo o la contraseña no son correctos.");
        return View(modelo);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CerrarSesion()
    {
        await _sesion.SignOutAsync();
        return RedirectToAction("Index", "Casos");
    }

    public IActionResult AccesoDenegado() => View();
}

public class RegistroViewModel
{
    [Required(ErrorMessage = "Escribe tu nombre.")]
    [StringLength(100)]
    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe tu correo.")]
    [EmailAddress(ErrorMessage = "Escribe un correo válido.")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe una contraseña.")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Contrasena { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirma la contraseña.")]
    [Compare(nameof(Contrasena), ErrorMessage = "Las contraseñas no coinciden.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar contraseña")]
    public string ConfirmarContrasena { get; set; } = string.Empty;
}

public class IniciarSesionViewModel
{
    [Required(ErrorMessage = "Escribe tu correo.")]
    [EmailAddress(ErrorMessage = "Escribe un correo válido.")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe tu contraseña.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Contrasena { get; set; } = string.Empty;

    [Display(Name = "Mantener mi sesión iniciada")]
    public bool Recordarme { get; set; }
}



