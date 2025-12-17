namespace LibraryManagement.Models;

public class LivreStatusDto
{
    public int LivreId { get; set; }
    public string Titre { get; set; } = string.Empty;
    public bool EstEmprunte { get; set; }
    public int? EmpruntId { get; set; }
    public int? ClientId { get; set; }
    public string? ClientNom { get; set; }
    public string? ClientPrenom { get; set; }
    public DateTime? DateRetourPrevue { get; set; }
}
