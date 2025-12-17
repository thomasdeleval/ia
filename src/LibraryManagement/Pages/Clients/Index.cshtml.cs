using System.ComponentModel.DataAnnotations;
using System.Linq;
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryManagement.Pages.Clients;

public class IndexModel : PageModel
{
    private readonly LibraryDataAccess _dataAccess;

    public IndexModel(LibraryDataAccess dataAccess)
    {
        _dataAccess = dataAccess;
    }

    public List<ClientDto> Clients { get; private set; } = new();

    [BindProperty]
    public ClientInput Input { get; set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadClientsAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostSaveAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadClientsAsync(cancellationToken);
            return Page();
        }

        var clientDto = new ClientDto
        {
            Id = Input.Id,
            Nom = Input.Nom,
            Prenom = Input.Prenom,
            Adresse = Input.Adresse,
            Email = Input.Email,
            Telephone = Input.Telephone
        };

        var saved = await _dataAccess.UpsertClientAsync(clientDto, cancellationToken);
        if (saved != null)
        {
            TempData["StatusMessage"] = $"Client '{saved.Prenom} {saved.Nom}' sauvegardé.";
        }

        return RedirectToPage();
    }

    private async Task LoadClientsAsync(CancellationToken cancellationToken)
    {
        Clients = (await _dataAccess.GetClientsAsync(cancellationToken)).ToList();
    }

    public class ClientInput
    {
        public int? Id { get; set; }

        [Required]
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
}
