using System.ComponentModel.DataAnnotations;
using Makerlab.Domain.Apparaten;

namespace Makerlab.Web.Components.Pages.Apparaten;

public class ReserveringForm
{
    [Required(ErrorMessage = "Apparaat is verplicht.")]
    public Apparaat Apparaat { get; set; } = null;

    [Required(ErrorMessage = "Begintijd is verplicht.")]
    public DateTime Begintijd { get; set; } = DateTime.Today.AddHours(9);

    [Required(ErrorMessage = "Eindtijd is verplicht.")]
    public DateTime Eindtijd { get; set; } = DateTime.Today.AddHours(10);

}