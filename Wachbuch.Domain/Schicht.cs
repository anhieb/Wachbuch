namespace Wachbuch.Domain;

public class Schicht
{
    // Neue Schicht beginnen
    public Schicht(string fahrzeug, DateTimeOffset beginn)
        : this(Guid.NewGuid(), fahrzeug, beginn, null)
    {
    }

    // Gespeicherte Schicht wiederherstellen
    public Schicht(Guid id, string fahrzeug, DateTimeOffset beginn, DateTimeOffset? ende)
    {
        Id = id;
        Fahrzeug = fahrzeug;
        Beginn = beginn;

        if (ende is not null)
        {
            Beenden(ende.Value);
        }
    }

    public Guid Id { get; }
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
