using GestioneNoleggiBiblioteca.DataAccess.Dto;
using GestioneNoleggiBiblioteca.DataAccess.Mappings;
using GestioneNoleggiBiblioteca.DataAccess.Repositories.Interfaces;
using GestioneNoleggiBiblioteca.DataAccess.Services.Interfaces;

namespace GestioneNoleggiBiblioteca.DataAccess.Services;

public class LibriService : ILibriService
{
    private readonly ILibriRepository _libriRepository;

    public LibriService(ILibriRepository libriRepository)
    {
        _libriRepository = libriRepository;
    }

    public async Task<List<LibroDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return (await _libriRepository.GetAllAsync(cancellationToken))
                                      .ToDtoList();
    }

    public async Task<LibroDto?> GetByIdAsync(int idLibro, CancellationToken cancellationToken = default)
    {
        return (await _libriRepository.GetByIdAsync(idLibro, cancellationToken))?
                                      .ToDto();
    }
}
