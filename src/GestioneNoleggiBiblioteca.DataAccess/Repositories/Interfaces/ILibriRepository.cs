using GestioneNoleggiBiblioteca.DataAccess.Entities;

namespace GestioneNoleggiBiblioteca.DataAccess.Repositories.Interfaces;

public interface ILibriRepository
{
    Task<List<Libro>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Libro?> GetByIdAsync(int idLibro, CancellationToken cancellationToken = default);
}
