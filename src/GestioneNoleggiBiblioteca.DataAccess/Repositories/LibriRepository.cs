using Dapper;
using GestioneNoleggiBiblioteca.DataAccess.Database;
using GestioneNoleggiBiblioteca.DataAccess.Entities;
using GestioneNoleggiBiblioteca.DataAccess.Repositories.Interfaces;
using System.Data;

namespace GestioneNoleggiBiblioteca.DataAccess.Repositories;

public class LibriRepository : AbstractRepository, ILibriRepository
{
    public LibriRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<List<Libro>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select IdLibro,
                   Isbn,
                   Titolo,
                   Autore,
                   Editore,
                   AnnoPubblicazione,
                   Genere,
                   CopieTotali
              from Libri
              order by Titolo, 
                       Autore, 
                       Editore
            """;

        var results = await conn.QueryAsync<Libro>(
            new CommandDefinition(
                sql,
                cancellationToken: cancellationToken));

        return results.AsList();
    }

    public async Task<Libro?> GetByIdAsync(int idLibro, CancellationToken cancellationToken = default)
    {
        using IDbConnection conn = await CreateConnectionAsync(cancellationToken);

        const string sql = """
            select IdLibro,
                   Isbn,
                   Titolo,
                   Autore,
                   Editore,
                   AnnoPubblicazione,
                   Genere,
                   CopieTotali
              from Libri
              order by Titolo, 
                       Autore, 
                       Editore
              where IdLIbro = @IdLIbro
            """;

        var row = await conn.QueryFirstOrDefaultAsync<Libro>(
            new CommandDefinition(
                sql,
                new { IdLibro = idLibro },
                cancellationToken: cancellationToken));

        return row;
    }
}
