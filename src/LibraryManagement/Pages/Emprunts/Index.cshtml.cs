using System.ComponentModel.DataAnnotations;
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;

namespace LibraryManagement.Pages.Emprunts;

public class IndexModel : PageModel
{
    private readonly LibraryDataAccess _dataAccess;

    public IndexModel(LibraryDataAccess dataAccess)
    {
        _dataAccess = dataAccess;
    }

    public List<LivreDto> Livres { get; private set; } = new();
    public List<ClientDto> Clients { get; private set; } = new();
    public List<EmpruntDto> EmpruntsActifs { get; private set; } = new();

    [BindProperty]
    public EmpruntInput NewLoan { get; set; } = new();

    [BindProperty]
    public RetourInput RetourForm { get; set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadPageDataAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostCreateAsync(CancellationToken cancellationToken)
    {
        ModelState.ClearValidationState(nameof(RetourForm));
        if (!TryValidateModel(NewLoan, nameof(NewLoan)))
        {
            await LoadPageDataAsync(cancellationToken);
            return Page();
        }

        var created = await _dataAccess.CreateEmpruntAsync(NewLoan.LivreId, NewLoan.ClientId, NewLoan.DateRetrait, NewLoan.DateRetourPrevue, cancellationToken);
        if (created != null)
        {
            TempData["StatusMessage"] = $"Emprunt #{created.Id} enregistré.";
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostReturnAsync(CancellationToken cancellationToken)
    {
        ModelState.ClearValidationState(nameof(NewLoan));
        if (!TryValidateModel(RetourForm, nameof(RetourForm)))
        {
            await LoadPageDataAsync(cancellationToken);
            return Page();
        }

        var returned = await _dataAccess.ReturnLivreAsync(RetourForm.EmpruntId, RetourForm.DateRetourReelle, cancellationToken);
        if (returned != null)
        {
            TempData["StatusMessage"] = $"Emprunt #{returned.Id} clôturé.";
        }

        return RedirectToPage();
    }

    private async Task LoadPageDataAsync(CancellationToken cancellationToken)
    {
        Livres = (await _dataAccess.GetLivresAsync(cancellationToken)).Where(l => !l.EstEmprunte).ToList();
        Clients = (await _dataAccess.GetClientsAsync(cancellationToken)).ToList();
        EmpruntsActifs = (await _dataAccess.GetActiveEmpruntsAsync(cancellationToken)).ToList();
    }

    public class EmpruntInput
    {
        [Required]
        [Display(Name = "Livre")]
        public int LivreId { get; set; }

        [Required]
        [Display(Name = "Client")]
        public int ClientId { get; set; }

        [Required]
        [Display(Name = "Date de retrait")]
        public DateTime DateRetrait { get; set; } = DateTime.Today;

        [Required]
        [Display(Name = "Date de retour prévue")]
        public DateTime DateRetourPrevue { get; set; } = DateTime.Today.AddDays(14);
    }

    public class RetourInput
    {
        [Required]
        [Display(Name = "Emprunt #")]
        public int EmpruntId { get; set; }

        [Required]
        [Display(Name = "Date de retour réelle")]
        public DateTime DateRetourReelle { get; set; } = DateTime.Today;
    }
}
