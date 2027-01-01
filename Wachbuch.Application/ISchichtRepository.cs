using Wachbuch.Domain;

namespace Wachbuch.Application;

public interface ISchichtRepository
{
    Task SpeichernAsync(Schicht schicht);
    Task<IReadOnlyList<Schicht>> AlleLadenAsync();
}
