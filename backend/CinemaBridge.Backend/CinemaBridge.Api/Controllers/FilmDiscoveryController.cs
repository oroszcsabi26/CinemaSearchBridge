using CinemaBridge.Application.Abstractions;
using CinemaBridge.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBridge.Api.Controllers
{
    [ApiController]
    [Route("movies")]
    public class FilmDiscoveryController : ControllerBase
    {
        private readonly IFilmQueryCoordinator _filmQueryCoordinator;

        public FilmDiscoveryController(IFilmQueryCoordinator filmQueryCoordinator)
        {
            _filmQueryCoordinator = filmQueryCoordinator;
        }

        [HttpGet("{movieTitle}")]
        [ProducesResponseType(typeof(FilmSearchResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<FilmSearchResponse>> SearchAsync(string movieTitle, [FromQuery] string api, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(movieTitle))
            {
                return BadRequest("Movie title is required.");
            }

            if (string.IsNullOrWhiteSpace(api))
            {
                return BadRequest("API name is required. Supported values: omdb, tmdb.");
            }

            try
            {
                var response = await _filmQueryCoordinator.SearchAsync(movieTitle, api, cancellationToken);

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Problem(
                    title: "External API configuration error.",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }
}