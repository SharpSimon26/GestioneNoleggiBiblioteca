using System.Data;

namespace GestioneNoleggiBiblioteca.DataAccess.Database;

public interface IDbConnectionFactory
{
    Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
}