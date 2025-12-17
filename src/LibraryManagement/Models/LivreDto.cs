using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models;

public class LivreDto
{
    public int? Id { get; set; }

    [Required]
    [Display(Name = "Titre")]
    public string Titre { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Auteur")]
    public string Auteur { get; set; } = string.Empty;

    [Required]
    [Display(Name = "ISBN")]
    public string ISBN { get; set; } = string.Empty;

    [Display(Name = "Année de publication")]
    [Range(1500, 2100)]
    public int AnneePublication { get; set; }

    [Display(Name = "Emprunté ?")]
    public bool EstEmprunte { get; set; }
}
