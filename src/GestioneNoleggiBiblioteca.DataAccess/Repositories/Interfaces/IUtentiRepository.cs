using GestioneNoleggiBiblioteca.DataAccess.Entities;

namespace GestioneNoleggiBiblioteca.DataAccess.Repositories.Interfaces;

public interface IUtentiRepository
{
    Task<List<Utente>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Utente?> GetByIdAsync(int idUtente, CancellationToken cancellationToken = default);
    Task<List<Utente>> FindUsers(string? numeroTessera, string? nome, string? cognome, CancellationToken cancellationToken = default);
}
