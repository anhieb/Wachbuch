using Wachbuch.Domain;

namespace Wachbuch.Application;

public class SchichtService
{
    private readonly ISchichtRepository _repository;

    public SchichtService(ISchichtRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Schicht>> AlleLadenAsync()
    {
        return _repository.AlleLadenAsync();
    }

    public async Task<Schicht?> LaufendeSchichtAsync()
    {
        var alle = await _repository.AlleLadenAsync();
        return alle.FirstOrDefault(s => s.Ende is null);
    }

    public async Task BeginnenAsync(string fahrzeug, DateTimeOffset jetzt)
    {
        if (await LaufendeSchichtAsync() is not null)
        {
            throw new InvalidOperationException("Es läuft bereits eine Schicht.");
        }

        await _repository.SpeichernAsync(new Schicht(fahrzeug, jetzt));
    }

    public async Task BeendenAsync(DateTimeOffset jetzt)
    {
        var laufende = await LaufendeSchichtAsync();

        if (laufende is null)
        {
            throw new InvalidOperationException("Es läuft gerade keine Schicht.");
        }

        laufende.Beenden(jetzt);
        await _repository.SpeichernAsync(laufende);
    }
}
