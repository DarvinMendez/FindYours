using Microsoft.AspNetCore.Identity;

namespace FindYours.Web.Modelos;

public class UsuarioAplicacion : IdentityUser
{
    public string NombreCompleto { get; set; } = string.Empty;
}