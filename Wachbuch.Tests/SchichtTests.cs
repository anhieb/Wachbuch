using Wachbuch.Domain;

namespace Wachbuch.Tests;

public class SchichtTests
{
    [Fact]
    public void Nachtschicht_ueber_Mitternacht_hat_richtige_Dauer()
    {
        // Gegeben: Beginn am 30.12. um 19:00 Uhr
        var beginn = new DateTimeOffset(2026, 12, 30, 19, 0, 0, TimeSpan.FromHours(1));
        var schicht = new Schicht("RTW 1", beginn);

        // Wenn: Ende am 31.12. um 07:00 Uhr
        var ende = new DateTimeOffset(2026, 12, 31, 7, 0, 0, TimeSpan.FromHours(1));
        schicht.Beenden(ende);

        // Dann: so viele Stunden hat sie gedauert
        Assert.Equal(TimeSpan.FromHours(12), schicht.Dauer);
    }

    [Fact]
    public void Ende_vor_Beginn_wird_abgelehnt()
    {
        // Gegeben: Beginn am 30.12. um 19:00 Uhr
        var beginn = new DateTimeOffset(2026, 12, 30, 19, 0, 0, TimeSpan.FromHours(1));
        var schicht = new Schicht("RTW 1", beginn);

        // Wenn: ein Ende, das nicht erlaubt ist
        var ende = new DateTimeOffset(2026, 12, 30, 17, 0, 0, TimeSpan.FromHours(1));

        // Dann: muss die Schicht es ablehnen
        Assert.Throws<ArgumentException>(() => schicht.Beenden(ende));
    }
}