using Microsoft.AspNetCore.Mvc;

namespace FindYours.Web.Controladores;

public class InicioController : Controller
{
    public IActionResult Privacidad() => View();
    public IActionResult Error() => View();
}