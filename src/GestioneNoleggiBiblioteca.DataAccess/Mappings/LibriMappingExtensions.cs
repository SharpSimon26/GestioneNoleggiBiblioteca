using GestioneNoleggiBiblioteca.DataAccess.Dto;
using GestioneNoleggiBiblioteca.DataAccess.Entities;

namespace GestioneNoleggiBiblioteca.DataAccess.Mappings;

public static class LibriMappingExtensions
{
    public static List<LibroDto> ToDtoList(this List<Libro> entities)
    {
        return entities.Select(x => x.ToDto())
                       .ToList();
    }

    public static LibroDto ToDto(this Libro entity)
    {
        return new LibroDto
        {
            IdLibro = entity.IdLibro,
            Isbn = entity.Isbn,
            Titolo = entity.Titolo,
            Autore = entity.Autore,
            Editore = entity.Editore,
            AnnoPubblicazione = entity.AnnoPubblicazione,
            Genere = entity.Genere,
            CopieTotali = entity.CopieTotali
        };
    }
}
