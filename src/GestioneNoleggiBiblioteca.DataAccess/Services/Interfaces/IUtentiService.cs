using GestioneNoleggiBiblioteca.DataAccess.Dto;
using GestioneNoleggiBiblioteca.DataAccess.Entities;

namespace GestioneNoleggiBiblioteca.DataAccess.Services.Interfaces;

public interface IUtentiService
{
    Task<List<UtenteDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UtenteDto?> GetByIdAsync(int idLibro, CancellationToken cancellationToken = default);
    Task<List<UtenteDto>> FindUsers(string? codiceTessera, string? nome, string? cognome, CancellationToken cancellationToken = default);
}
