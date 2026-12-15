using GestioneNoleggiBiblioteca.DataAccess.Dto;
using GestioneNoleggiBiblioteca.DataAccess.Entities;

namespace GestioneNoleggiBiblioteca.DataAccess.Mappings;

public static class UtentiMappingExtensions
{
    public static List<UtenteDto> ToDtoList(this List<Utente> entities)
    {
        return entities.Select(x => x.ToDto())
                       .ToList();
    }

    public static UtenteDto ToDto(this Utente entity)
    {
        return new UtenteDto
        {
            IdUtente = entity.IdUtente,
            CodiceTessera = entity.CodiceTessera,
            Nome = entity.Nome,
            Cognome = entity.Cognome,
            Email = entity.Email,
            Telefono = entity.Telefono,
            DataIscrizione = entity.DataIscrizione,
            Attivo = entity.Attivo
        };
    }
}
