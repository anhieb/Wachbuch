using Wachbuch.Application;
using Wachbuch.Infrastructure;

namespace Wachbuch.Tests;

public class SchichtServiceTests
{
    [Fact]
    public async Task Zweite_Schicht_wird_abgelehnt_solange_eine_laeuft()
    {
        // Gegeben: eine laufende Schicht auf RTW 1
        var datei = Path.Combine(Path.GetTempPath(), $"wachbuch-test-{Guid.NewGuid()}.db");
        var service = new SchichtService(new SqliteSchichtRepository(datei));
        var beginn = new DateTimeOffset(2026, 12, 30, 19, 0, 0, TimeSpan.FromHours(1));
        await service.BeginnenAsync("RTW 1", beginn);

        // Wenn: zwei Stunden spaeter eine zweite Schicht beginnen soll
        // Dann: lehnt der Service das ab
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.BeginnenAsync("RTW 2", beginn.AddHours(2)));

        // Und: diese Schicht laeuft danach noch
        var laufende = await service.LaufendeSchichtAsync();
        Assert.NotNull(laufende);
        Assert.Equal("RTW 1", laufende.Fahrzeug);
    }
}
