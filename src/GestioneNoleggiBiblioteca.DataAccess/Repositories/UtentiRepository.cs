using Dapper;
using GestioneNoleggiBiblioteca.DataAccess.Database;
using GestioneNoleggiBiblioteca.DataAccess.Entities;
using GestioneNoleggiBiblioteca.DataAccess.Repositories.Interfaces;
using System.Data;

namespace GestioneNoleggiBiblioteca.DataAccess.Repositories;

public class UtentiRepository : AbstractRepository, IUtentiRepository
{
    public UtentiRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<List<Utente>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select IdUtente,
                   CodiceTessera,
                   Nome,
                   Cognome,
                   Email,
                   Telefono,
                   DataIscrizione,
                   Attivo
            from Utenti
            order by Cognome, 
                     Nome;
            """;

        var results = await conn.QueryAsync<Utente>(
            new CommandDefinition(
                sql,
                cancellationToken: cancellationToken));

        return results.AsList();
    }

    public async Task<Utente?> GetByIdAsync(int idUtente, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select IdUtente,
                   CodiceTessera,
                   Nome,
                   Cognome,
                   Email,
                   Telefono,
                   DataIscrizione,
                   Attivo
            from Utenti
            where IdUtente = @IdUtente
            order by Cognome, 
                     Nome;
            """;

        var row = await conn.QueryFirstOrDefaultAsync<Utente>(
            new CommandDefinition(
                sql,
                new { IdUtente = idUtente },
                cancellationToken: cancellationToken));

        return row;
    }

    public async Task<List<Utente>> FindUsers(string? codiceTessera, string? nome, string? cognome, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select IdUtente,
                   CodiceTessera,
                   Nome,
                   Cognome,
                   Email,
                   Telefono,
                   DataIscrizione,
                   Attivo
            from Utenti
            where (@CodiceTessera IS NULL OR CodiceTessera LIKE '%' + @CodiceTessera + '%')
                   AND (@Nome IS NULL OR Nome LIKE '%' + @Nome + '%')
                   AND (@Cognome IS NULL OR Cognome LIKE '%' + @Cognome + '%')
            order by Cognome, 
                     Nome;
            """;

        var results = await conn.QueryAsync<Utente>(
            new CommandDefinition(
                sql,
                new { CodiceTessera = codiceTessera, Nome = nome, Cognome = cognome },
                cancellationToken: cancellationToken));

        return results.AsList();
    }
}
