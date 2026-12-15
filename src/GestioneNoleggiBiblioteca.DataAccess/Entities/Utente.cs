namespace GestioneNoleggiBiblioteca.DataAccess.Entities;

public class Utente
{
    public int IdUtente { get; set; }
    public required string CodiceTessera { get; set; }
    public required string Nome { get; set; }
    public required string Cognome { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public DateTime DataIscrizione { get; set; }
    public bool Attivo { get; set; } = true;
}
