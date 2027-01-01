using SQLite;
using Wachbuch.Application;
using Wachbuch.Domain;

namespace Wachbuch.Infrastructure;

// So sieht eine Schicht als Zeile in der Datenbank aus
public class SchichtZeile
{
    [PrimaryKey]
    public string Id { get; set; } = "";
    public string Fahrzeug { get; set; } = "";
    public long BeginnUtcTicks { get; set; }
    public long? EndeUtcTicks { get; set; }
}

public class SqliteSchichtRepository : ISchichtRepository
{
    private readonly SQLiteAsyncConnection _db;

    public SqliteSchichtRepository(string dateipfad)
    {
        _db = new SQLiteAsyncConnection(dateipfad);
    }

    public async Task SpeichernAsync(Schicht schicht)
    {
        await _db.CreateTableAsync<SchichtZeile>();

        var zeile = new SchichtZeile
        {
            Id = schicht.Id.ToString(),
            Fahrzeug = schicht.Fahrzeug,
            BeginnUtcTicks = schicht.Beginn.UtcTicks,
            EndeUtcTicks = schicht.Ende?.UtcTicks
        };

        await _db.InsertOrReplaceAsync(zeile);
    }

    public async Task<IReadOnlyList<Schicht>> AlleLadenAsync()
    {
        await _db.CreateTableAsync<SchichtZeile>();

        var zeilen = await _db.Table<SchichtZeile>()
            .OrderByDescending(z => z.BeginnUtcTicks)
            .ToListAsync();

        return zeilen.Select(ZuSchicht).ToList();
    }

    private static Schicht ZuSchicht(SchichtZeile zeile)
    {
        var beginn = new DateTimeOffset(zeile.BeginnUtcTicks, TimeSpan.Zero);

        DateTimeOffset? ende = null;
        if (zeile.EndeUtcTicks is not null)
        {
            ende = new DateTimeOffset(zeile.EndeUtcTicks.Value, TimeSpan.Zero);
        }

        return new Schicht(Guid.Parse(zeile.Id), zeile.Fahrzeug, beginn, ende);
    }
}
