using System.ComponentModel.DataAnnotations;
using System.Linq;
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryManagement.Pages.Livres;

public class IndexModel : PageModel
{
    private readonly LibraryDataAccess _dataAccess;

    public IndexModel(LibraryDataAccess dataAccess)
    {
        _dataAccess = dataAccess;
    }

    public List<LivreDto> Livres { get; private set; } = new();

    [BindProperty]
    public LivreInput Input { get; set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadLivresAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostSaveAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadLivresAsync(cancellationToken);
            return Page();
        }

        var livreDto = new LivreDto
        {
            Id = Input.Id,
            Titre = Input.Titre,
            Auteur = Input.Auteur,
            ISBN = Input.ISBN,
            AnneePublication = Input.AnneePublication,
            EstEmprunte = Input.EstEmprunte
        };

        var saved = await _dataAccess.UpsertLivreAsync(livreDto, cancellationToken);
        if (saved != null)
        {
            TempData["StatusMessage"] = $"Livre '{saved.Titre}' sauvegardé.";
        }

        return RedirectToPage();
    }

    private async Task LoadLivresAsync(CancellationToken cancellationToken)
    {
        Livres = (await _dataAccess.GetLivresAsync(cancellationToken)).ToList();
    }

    public class LivreInput
    {
        public int? Id { get; set; }

        [Required]
        [Display(Name = "Titre")]
        public string Titre { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Auteur")]
        public string Auteur { get; set; } = string.Empty;

        [Required]
        public string ISBN { get; set; } = string.Empty;

        [Display(Name = "Année de publication")]
        [Range(1500, 2100)]
        public int AnneePublication { get; set; }

        [Display(Name = "Déjà emprunté ?")]
        public bool EstEmprunte { get; set; }
    }
}
