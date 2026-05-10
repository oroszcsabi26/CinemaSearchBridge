using CinemaBridge.Api.Controllers;
using CinemaBridge.Application.Abstractions;
using CinemaBridge.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBridge.Tests.ApiTests
{
    public class FilmDiscoveryControllerTests
    {
        [Fact]
        public async Task SearchAsync_WhenApiParameterIsMissing_ReturnsBadRequest()
        {
            var coordinator = new NeverCalledFilmCoordinator();
            var controller = new FilmDiscoveryController(coordinator);

            var result = await controller.SearchAsync(
                "Northern Signal",
                "",
                CancellationToken.None);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);

            Assert.Equal("API name is required. Supported values: omdb, tmdb.", badRequestResult.Value);
        }

        [Fact]
        public async Task SearchAsync_WhenMovieTitleIsMissing_ReturnsBadRequest()
        {
            var coordinator = new NeverCalledFilmCoordinator();
            var controller = new FilmDiscoveryController(coordinator);

            var result = await controller.SearchAsync(
                "",
                "omdb",
                CancellationToken.None);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);

            Assert.Equal("Movie title is required.", badRequestResult.Value);
        }

        [Fact]
        public async Task SearchAsync_WhenRequestIsValid_ReturnsOkWithMovies()
        {
            var coordinator = new SuccessfulFilmCoordinator();
            var controller = new FilmDiscoveryController(coordinator);

            var result = await controller.SearchAsync(
                "Harbor of Glass",
                "tmdb",
                CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<FilmSearchResponse>(okResult.Value);

            Assert.Single(response.Movies);
            Assert.Equal("Harbor of Glass", response.Movies[0].Title);
            Assert.Equal("2011", response.Movies[0].Year);
            Assert.Contains("Mara Veldt", response.Movies[0].Directors);
        }

        private class SuccessfulFilmCoordinator : IFilmQueryCoordinator
        {
            public Task<FilmSearchResponse> SearchAsync(string requestedTitle, string selectedApi, CancellationToken cancellationToken)
            {
                var response = new FilmSearchResponse
                {
                    Movies = new List<FilmMatchItem>
                    {
                        new FilmMatchItem
                        {
                            Title = "Harbor of Glass",
                            Year = "2011",
                            Directors = new List<string>
                            {
                                "Mara Veldt"
                            }
                        }
                    }
                };

                return Task.FromResult(response);
            }
        }

        private class NeverCalledFilmCoordinator : IFilmQueryCoordinator
        {
            public Task<FilmSearchResponse> SearchAsync(string requestedTitle, string selectedApi, CancellationToken cancellationToken)
            {
                throw new InvalidOperationException("This coordinator should not be called during validation tests.");
            }
        }
    }
}