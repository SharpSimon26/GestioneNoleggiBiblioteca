using GestioneNoleggiBiblioteca.DataAccess.Dto;
using GestioneNoleggiBiblioteca.DataAccess.Mappings;
using GestioneNoleggiBiblioteca.DataAccess.Repositories.Interfaces;
using GestioneNoleggiBiblioteca.DataAccess.Services.Interfaces;

namespace GestioneNoleggiBiblioteca.DataAccess.Services;

public class UtentiService : IUtentiService
{
    private readonly IUtentiRepository _utentiRepository;

    public UtentiService(IUtentiRepository utentiRepository)
    {
        _utentiRepository = utentiRepository;
    }

    public async Task<List<UtenteDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return (await _utentiRepository.GetAllAsync(cancellationToken)).ToDtoList();
    }

    public async Task<UtenteDto?> GetByIdAsync(int idLibro, CancellationToken cancellationToken = default)
    {
        return (await _utentiRepository.GetByIdAsync(idLibro, cancellationToken))?
                                       .ToDto();
    }
}
