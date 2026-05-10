using CinemaBridge.Application.Models;

namespace CinemaBridge.Application.Abstractions
{
    public interface IFilmQueryCoordinator
    {
        Task<FilmSearchResponse> SearchAsync(string requestedTitle, string selectedApi, CancellationToken cancellationToken);
    }
}