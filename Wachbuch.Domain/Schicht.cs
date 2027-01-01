namespace Wachbuch.Domain;

public class Schicht
{
    public Schicht(string fahrzeug, DateTimeOffset beginn)
    {
        Fahrzeug = fahrzeug;
        Beginn = beginn;
    }

    public string Fahrzeug { get; }
    public DateTimeOffset Beginn { get; }

    // Leer, solange die Schicht noch laeuft
    public DateTimeOffset? Ende { get; private set; }
    public TimeSpan? Dauer => Ende - Beginn;

    public void Beenden(DateTimeOffset ende)
    {
        if (ende <= Beginn)
        {
            throw new ArgumentException("Das Ende muss nach dem Beginn liegen.");
        }

        Ende = ende;
    }
}