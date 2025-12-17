using System.Linq;
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryManagement.Pages.Rapports;

public class ClientsModel : PageModel
{
    private readonly LibraryDataAccess _dataAccess;

    public ClientsModel(LibraryDataAccess dataAccess)
    {
        _dataAccess = dataAccess;
    }

    public List<ClientDto> Clients { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Clients = (await _dataAccess.GetClientsAsync(cancellationToken)).ToList();
    }

    public async Task<IActionResult> OnGetReportAsync(int clientId, CancellationToken cancellationToken)
    {
        if (clientId <= 0)
        {
            return BadRequest("clientId manquant");
        }

        var result = await _dataAccess.GetRapportClientAsync(clientId, cancellationToken);
        return new JsonResult(result ?? new ClientReportResult());
    }
}
