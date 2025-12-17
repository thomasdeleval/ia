using System.Linq;
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryManagement.Pages.Rapports;

public class LivresModel : PageModel
{
    private readonly LibraryDataAccess _dataAccess;

    public LivresModel(LibraryDataAccess dataAccess)
    {
        _dataAccess = dataAccess;
    }

    public List<LivreDto> Livres { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Livres = (await _dataAccess.GetLivresAsync(cancellationToken)).ToList();
    }

    public async Task<IActionResult> OnGetStatutAsync(int livreId, CancellationToken cancellationToken)
    {
        if (livreId <= 0)
        {
            return BadRequest("livreId manquant");
        }

        var status = await _dataAccess.GetStatutLivreAsync(livreId, cancellationToken);
        return new JsonResult(status ?? new LivreStatusDto { LivreId = livreId });
    }
}
