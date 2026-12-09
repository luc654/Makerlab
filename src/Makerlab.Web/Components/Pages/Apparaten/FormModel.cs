using System.ComponentModel.DataAnnotations;

namespace Makerlab.Web.Components.Pages.Apparaten;

public class ApparaatForm
{
    [Required(ErrorMessage = "Naam is verplicht.")]
    [StringLength(100)]
    public string Naam { get; set; } = "";

    [Required(ErrorMessage = "Locatie is verplicht.")]
    [StringLength(100)]
    public string Locatie { get; set; } = "";
}