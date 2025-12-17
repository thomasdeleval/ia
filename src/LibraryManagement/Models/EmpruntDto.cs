namespace LibraryManagement.Models;

public class EmpruntDto
{
    public int Id { get; set; }
    public int LivreId { get; set; }
    public string LivreTitre { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public string ClientNomComplet { get; set; } = string.Empty;
    public DateTime DateRetrait { get; set; }
    public DateTime DateRetourPrevue { get; set; }
    public DateTime? DateRetourReelle { get; set; }
}
