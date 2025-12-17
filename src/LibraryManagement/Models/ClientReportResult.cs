namespace LibraryManagement.Models;

public class ClientReportResult
{
    public List<ClientLoanItem> EmpruntsEnCours { get; } = new();
    public List<ClientLoanItem> LivresEnRetard { get; } = new();
    public ClientReportSummary Summary { get; set; } = new();
}

public class ClientLoanItem
{
    public int EmpruntId { get; set; }
    public int LivreId { get; set; }
    public string LivreTitre { get; set; } = string.Empty;
    public DateTime DateRetrait { get; set; }
    public DateTime DateRetourPrevue { get; set; }
    public int? JoursRetard { get; set; }
}

public class ClientReportSummary
{
    public DateTime? DerniereVisite { get; set; }
    public int LivresActifs { get; set; }
}
