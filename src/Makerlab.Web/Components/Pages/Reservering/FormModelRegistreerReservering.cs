using System.ComponentModel.DataAnnotations;
using Makerlab.Domain.Apparaten;
using Makerlab.Domain.Gebruiker;

namespace Makerlab.Web.Components.Pages.Apparaten;

public class FormModelRegistreerReservering
{
    [Required(ErrorMessage = "Werkelijke begintijd is verplicht.")]
    public DateTime WerkelijkBegin { get; set; }

    [Required(ErrorMessage = "Werkelijke eindtijd is verplicht.")]
    public DateTime WerkelijkEind { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Aantal gram kan niet negatief zijn.")]
    public int Gram { get; set; }

    public GebruikerEnums Rol { get; set; } = GebruikerEnums.Student;

}