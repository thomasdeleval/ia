using System.Data;
using System.Data.Common;
using System.Linq;
using LibraryManagement.Models;
using MySqlConnector;

namespace LibraryManagement.Data;

public class LibraryDataAccess
{
    private readonly string _connectionString;

    public LibraryDataAccess(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LibraryDBConnection")
            ?? throw new InvalidOperationException("La chaîne de connexion 'LibraryDBConnection' est introuvable.");
    }

    public async Task<IReadOnlyList<LivreDto>> GetLivresAsync(CancellationToken cancellationToken = default)
    {
        var livres = new List<LivreDto>();
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("PS_Livres_GetAll", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            livres.Add(MapLivre(reader));
        }

        return livres;
    }

    public async Task<LivreDto?> UpsertLivreAsync(LivreDto livre, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("PS_Livres_Upsert", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add(CreateNullable("@Id", livre.Id));
        command.Parameters.AddWithValue("@Titre", livre.Titre);
        command.Parameters.AddWithValue("@Auteur", livre.Auteur);
        command.Parameters.AddWithValue("@ISBN", livre.ISBN);
        command.Parameters.AddWithValue("@AnneePublication", livre.AnneePublication);
        command.Parameters.AddWithValue("@EstEmprunte", livre.EstEmprunte);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapLivre(reader);
        }

        return null;
    }

    public async Task<IReadOnlyList<ClientDto>> GetClientsAsync(CancellationToken cancellationToken = default)
    {
        var clients = new List<ClientDto>();
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("PS_Clients_GetAll", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            clients.Add(MapClient(reader));
        }

        return clients;
    }

    public async Task<ClientDto?> UpsertClientAsync(ClientDto client, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("PS_Clients_Upsert", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add(CreateNullable("@Id", client.Id));
        command.Parameters.AddWithValue("@Nom", client.Nom);
        command.Parameters.AddWithValue("@Prenom", client.Prenom);
        command.Parameters.AddWithValue("@Adresse", client.Adresse);
        command.Parameters.AddWithValue("@Email", client.Email);
        command.Parameters.AddWithValue("@Telephone", client.Telephone);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapClient(reader);
        }

        return null;
    }

    public async Task<IReadOnlyList<EmpruntDto>> GetActiveEmpruntsAsync(CancellationToken cancellationToken = default)
    {
        var emprunts = new List<EmpruntDto>();
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("PS_Emprunts_GetActifs", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            emprunts.Add(MapEmprunt(reader));
        }

        return emprunts;
    }

    public async Task<EmpruntDto?> CreateEmpruntAsync(int livreId, int clientId, DateTime dateRetrait, DateTime dateRetourPrevue, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("PS_CreerEmprunt", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@LivreId", livreId);
        command.Parameters.AddWithValue("@ClientId", clientId);
        command.Parameters.AddWithValue("@DateRetrait", dateRetrait);
        command.Parameters.AddWithValue("@DateRetourPrevue", dateRetourPrevue);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapEmprunt(reader);
        }

        return null;
    }

    public async Task<EmpruntDto?> ReturnLivreAsync(int empruntId, DateTime dateRetourReelle, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("PS_RetournerLivre", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@EmpruntId", empruntId);
        command.Parameters.AddWithValue("@DateRetourReelle", dateRetourReelle);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapEmprunt(reader);
        }

        return null;
    }

    public async Task<ClientReportResult?> GetRapportClientAsync(int clientId, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("PS_GetRapportClient", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@ClientId", clientId);

        var report = new ClientReportResult();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            report.EmpruntsEnCours.Add(MapClientLoan(reader));
        }

        if (await reader.NextResultAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                report.LivresEnRetard.Add(MapClientLoan(reader));
            }
        }

        if (await reader.NextResultAsync(cancellationToken) && await reader.ReadAsync(cancellationToken))
        {
            report.Summary = new ClientReportSummary
            {
                DerniereVisite = reader.IsDBNull(0) ? null : reader.GetDateTime(0),
                LivresActifs = reader.IsDBNull(1) ? 0 : reader.GetInt32(1)
            };
        }

        return report;
    }

    public async Task<LivreStatusDto?> GetStatutLivreAsync(int livreId, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("PS_GetStatutLivre", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddWithValue("@LivreId", livreId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapLivreStatus(reader);
        }

        return null;
    }

    private async Task<MySqlConnection> OpenConnectionAsync(CancellationToken cancellationToken)
    {
        var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    private static MySqlParameter CreateNullable(string name, object? value)
        => new(name, value ?? DBNull.Value);

    private static LivreDto MapLivre(DbDataReader reader) => new()
    {
        Id = reader.GetInt32(reader.GetOrdinal("Id")),
        Titre = reader.GetString(reader.GetOrdinal("Titre")),
        Auteur = reader.GetString(reader.GetOrdinal("Auteur")),
        ISBN = reader.GetString(reader.GetOrdinal("ISBN")),
        AnneePublication = reader.GetInt32(reader.GetOrdinal("AnneePublication")),
        EstEmprunte = reader.GetBoolean(reader.GetOrdinal("EstEmprunte"))
    };

    private static ClientDto MapClient(DbDataReader reader) => new()
    {
        Id = reader.GetInt32(reader.GetOrdinal("Id")),
        Nom = reader.GetString(reader.GetOrdinal("Nom")),
        Prenom = reader.GetString(reader.GetOrdinal("Prenom")),
        Adresse = reader.GetString(reader.GetOrdinal("Adresse")),
        Email = reader.GetString(reader.GetOrdinal("Email")),
        Telephone = reader.GetString(reader.GetOrdinal("Telephone"))
    };

    private static EmpruntDto MapEmprunt(DbDataReader reader)
    {
        var emprunt = new EmpruntDto
        {
            Id = reader.GetInt32(reader.GetOrdinal("EmpruntId")),
            LivreId = reader.GetInt32(reader.GetOrdinal("LivreId")),
            ClientId = reader.GetInt32(reader.GetOrdinal("ClientId")),
            DateRetrait = reader.GetDateTime(reader.GetOrdinal("DateRetrait")),
            DateRetourPrevue = reader.GetDateTime(reader.GetOrdinal("DateRetourPrevue"))
        };

        if (HasColumn(reader, "DateRetourReelle") && !reader.IsDBNull(reader.GetOrdinal("DateRetourReelle")))
        {
            emprunt.DateRetourReelle = reader.GetDateTime(reader.GetOrdinal("DateRetourReelle"));
        }

        if (HasColumn(reader, "LivreTitre"))
        {
            emprunt.LivreTitre = reader["LivreTitre"].ToString() ?? string.Empty;
        }

        if (HasColumn(reader, "Nom") || HasColumn(reader, "Prenom"))
        {
            var nom = HasColumn(reader, "Nom") ? reader["Nom"].ToString() : string.Empty;
            var prenom = HasColumn(reader, "Prenom") ? reader["Prenom"].ToString() : string.Empty;
            emprunt.ClientNomComplet = string.Join(" ", new[] { prenom, nom }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }

        return emprunt;
    }

    private static ClientLoanItem MapClientLoan(DbDataReader reader)
    {
        var item = new ClientLoanItem
        {
            EmpruntId = reader.GetInt32(reader.GetOrdinal("EmpruntId")),
            LivreId = reader.GetInt32(reader.GetOrdinal("LivreId")),
            LivreTitre = reader.GetString(reader.GetOrdinal("Titre")),
            DateRetrait = reader.GetDateTime(reader.GetOrdinal("DateRetrait")),
            DateRetourPrevue = reader.GetDateTime(reader.GetOrdinal("DateRetourPrevue"))
        };

        if (HasColumn(reader, "JoursRetard") && !reader.IsDBNull(reader.GetOrdinal("JoursRetard")))
        {
            item.JoursRetard = reader.GetInt32(reader.GetOrdinal("JoursRetard"));
        }

        return item;
    }

    private static LivreStatusDto MapLivreStatus(DbDataReader reader)
    {
        var dto = new LivreStatusDto
        {
            LivreId = reader.GetInt32(reader.GetOrdinal("LivreId")),
            Titre = reader.GetString(reader.GetOrdinal("Titre")),
            EstEmprunte = reader.GetBoolean(reader.GetOrdinal("EstEmprunte"))
        };

        if (HasColumn(reader, "EmpruntId") && !reader.IsDBNull(reader.GetOrdinal("EmpruntId")))
        {
            dto.EmpruntId = reader.GetInt32(reader.GetOrdinal("EmpruntId"));
        }

        if (HasColumn(reader, "ClientId") && !reader.IsDBNull(reader.GetOrdinal("ClientId")))
        {
            dto.ClientId = reader.GetInt32(reader.GetOrdinal("ClientId"));
        }

        if (HasColumn(reader, "Nom") && !reader.IsDBNull(reader.GetOrdinal("Nom")))
        {
            dto.ClientNom = reader.GetString(reader.GetOrdinal("Nom"));
        }

        if (HasColumn(reader, "Prenom") && !reader.IsDBNull(reader.GetOrdinal("Prenom")))
        {
            dto.ClientPrenom = reader.GetString(reader.GetOrdinal("Prenom"));
        }

        if (HasColumn(reader, "DateRetourPrevue") && !reader.IsDBNull(reader.GetOrdinal("DateRetourPrevue")))
        {
            dto.DateRetourPrevue = reader.GetDateTime(reader.GetOrdinal("DateRetourPrevue"));
        }

        return dto;
    }

    private static bool HasColumn(IDataRecord reader, string columnName)
    {
        for (var i = 0; i < reader.FieldCount; i++)
        {
            if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
