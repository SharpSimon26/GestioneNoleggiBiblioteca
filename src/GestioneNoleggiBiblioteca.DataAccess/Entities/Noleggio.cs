namespace GestioneNoleggiBiblioteca.DataAccess.Entities;

public class Noleggio
{
    public int IdNoleggio { get; set; }
    public int IdUtente { get; set; }
    public DateTime DataInizio { get; set; }
    public DateTime DataRestituzionePrevista { get; set; }
    public DateTime DataRestituzione { get; set; }
}
