using System.ComponentModel.DataAnnotations;
using Makerlab.Domain.Apparaten;

namespace Makerlab.Web.Components.Pages.Apparaten;

public class ApparaatForm
{
    [Required(ErrorMessage = "Naam is verplicht.")]
    [StringLength(100)]
    public string Naam { get; set; } = "";

    [Required(ErrorMessage = "Locatie is verplicht.")]
    [StringLength(100)]
    public string Locatie { get; set; } = "";
    
    [Required(ErrorMessage = "Type is verplicht.")]
    public MetaApparaatSubTypes Type { get; set; } = MetaApparaatSubTypes.Snijder;
}