using GestioneNoleggiBiblioteca.DataAccess.Dto;

namespace GestioneNoleggiBiblioteca.DataAccess.Services.Interfaces;

public interface ILibriService
{
    Task<List<LibroDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<LibroDto?> GetByIdAsync(int idLibro, CancellationToken cancellationToken = default);
}
