using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models;

public class ClientDto
{
    public int? Id { get; set; }

    [Required]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required]
    public string Adresse { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;
}
