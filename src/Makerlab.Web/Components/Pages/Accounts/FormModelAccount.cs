using System.ComponentModel.DataAnnotations;
using Makerlab.Domain.Gebruiker;

namespace Makerlab.Web.Components.Pages.Accounts;

public class AccountForm
{
    [Required(ErrorMessage = "Gebruikersnaam is verplicht.")]
    [StringLength(100)]
    public string Naam { get; set; } = "";

    [Required(ErrorMessage = "E-mail is verplicht.")]
    [EmailAddress(ErrorMessage = "Vul een geldig e-mailadres in.")]
    public string Email { get; set; } = "";

    public string? Wachtwoord { get; set; }

    public GebruikerEnums Rol { get; set; } = GebruikerEnums.Student;
}
