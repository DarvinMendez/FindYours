using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace FindYours.Web.Modelos;

public class CasoPersonaDesaparecida
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Escribe el nombre de la persona.")]
    [StringLength(120)]
    [Display(Name = "Nombre de la persona")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Range(0, 120, ErrorMessage = "La edad debe estar entre 0 y 120.")]
    [Display(Name = "Edad")]
    public int? Edad { get; set; }

    [StringLength(30)]
    [Display(Name = "Sexo")]
    public string? Sexo { get; set; }

    [StringLength(1000)]
    [Display(Name = "Descripción física")]
    public string? Descripcion { get; set; }

    [StringLength(100)]
    [Display(Name = "Provincia")]
    public string Provincia { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Municipio")]
    public string Municipio { get; set; } = string.Empty;

    [StringLength(150)]
    [Display(Name = "Sector o zona aproximada")]
    public string? ZonaAproximada { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha en que fue vista por última vez")]
    public DateTime? FechaUltimaVez { get; set; }

    [StringLength(1000)]
    [Display(Name = "Circunstancias o información adicional")]
    public string? InformacionAdicional { get; set; }
    public string UsuarioResponsableId { get; set; } = string.Empty;

    [ValidateNever] public UsuarioAplicacion UsuarioResponsable { get; set; } = null!;

    public DateTime FechaPublicacion { get; set; } = DateTime.UtcNow;

    [Display(Name = "Publicación aprobada")]
    public bool Aprobado { get; set; }

    [StringLength(30)]
    [Display(Name = "Estado")]
    public string Estado { get; set; } = "En búsqueda";
}

