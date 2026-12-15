namespace GestioneNoleggiBiblioteca.DataAccess.Entities;

public class Libro
{
    public int IdLibro { get; set; }
    public required string Isbn { get; set; }
    public required string Titolo { get; set; }
    public required string Autore { get; set; }
    public required string Editore { get; set; }
    public int AnnoPubblicazione { get; set; }
    public required string Genere { get; set; }
    public int CopieTotali { get; set; }
}
