using GestioneNoleggiBiblioteca.DataAccess.Dto;

namespace GestioneNoleggiBiblioteca.DataAccess.Services.Interfaces;

public interface IUtentiService
{
    Task<List<UtenteDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UtenteDto?> GetByIdAsync(int idLibro, CancellationToken cancellationToken = default);
}
