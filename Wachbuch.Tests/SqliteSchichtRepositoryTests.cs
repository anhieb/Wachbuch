using Wachbuch.Domain;
using Wachbuch.Infrastructure;

namespace Wachbuch.Tests;

public class SqliteSchichtRepositoryTests
{
    [Fact]
    public async Task Beendete_Schicht_wird_aktualisiert_und_nicht_doppelt_gespeichert()
    {
        // Gegeben: eine leere Datenbank und eine laufende, gespeicherte Schicht
        var datei = Path.Combine(Path.GetTempPath(), $"wachbuch-test-{Guid.NewGuid()}.db");
        var repository = new SqliteSchichtRepository(datei);
        var beginn = new DateTimeOffset(2026, 12, 30, 19, 0, 0, TimeSpan.FromHours(1));
        var ende = new DateTimeOffset(2026, 12, 31, 7, 0, 0, TimeSpan.FromHours(1));
        var schicht = new Schicht("RTW 1", beginn);
        await repository.SpeichernAsync(schicht);

        // Wenn: dieselbe Schicht beendet und noch einmal gespeichert wird
        schicht.Beenden(ende);
        await repository.SpeichernAsync(schicht);

        // Dann: so viele Schichten stehen in der Datenbank
        var erwarteteAnzahl = 1;
        var geladen = await repository.AlleLadenAsync();
        Assert.Equal(erwarteteAnzahl, geladen.Count);
        Assert.Equal(schicht.Id, geladen[0].Id);
        Assert.Equal(ende, geladen[0].Ende);
    }
}
