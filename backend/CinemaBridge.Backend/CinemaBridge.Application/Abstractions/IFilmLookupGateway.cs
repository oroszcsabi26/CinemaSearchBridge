using CinemaBridge.Application.Models;

namespace CinemaBridge.Application.Abstractions
{
    public interface IFilmLookupGateway
    {
        string SourceKey { get; }

        Task<List<FilmMatchItem>> SearchAsync(string title, CancellationToken cancellationToken);
    }
}