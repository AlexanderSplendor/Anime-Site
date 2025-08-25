using AnimeLibrary.Application.DTOs;
using AnimeLibrary.Application.Features.Animes.Commands.Create;
using AnimeLibrary.Application.Features.Animes.Commands.Delete;
using AnimeLibrary.Application.Features.Animes.Commands.Update;
using AnimeLibrary.Application.Features.Animes.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AnimeLibrary.API.Controllers
{
    [Route("api/[controller]")] // API endpoint route: /api/anime
    [ApiController]  // Automatically handles model validation and responses
    public class AnimeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AnimeController(IMediator mediator)
        {
            _mediator = mediator; // Inject MediatR to send queries/commands to the handlers
        }

        // GET: api/anime
        [HttpGet]
        public async Task<ActionResult<List<AnimeDto>>> GetAllAnimes()
        {
            var query = new GetAllAnimeQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // GET: api/anime/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<AnimeDto>> GetAnimeById(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Invalid anime ID.");
            }
            var query = new GetAnimeByIdQuery(id);
            var result = await _mediator.Send(new GetAnimeByIdQuery(id));
            if (result == null)
            {
                return NotFound($"Anime with ID {id} not found.");
            }
            return Ok(result);
        }


        // GET: api/anime/search?query=Naruto
        [HttpGet("search")]
        public async Task<ActionResult<List<SearchAnimeDto>>> SearchAnimeByTitle([FromQuery] string title)
        {
            var result = await _mediator.Send(new SearchAnimeByTitleQuery { Title = title });

            if (result == null || !result.Any())
                return NotFound("No anime found with that title.");

            return Ok(result);
        }
        

        [HttpPost("")]
        public async Task<ActionResult<List<AnimeDto>>> CreateMultipleAnimes([FromBody] List<AnimeDto> animes)
        {
            if (animes == null || !animes.Any())
                return BadRequest("No anime data provided.");

            var command = new CreateMultipleAnimeCommand(animes);
            var result = await _mediator.Send(command);
            return Ok(result);
        }



        [HttpPut]
        public async Task<ActionResult<AnimeDto>> UpdateAnime([FromBody] UpdateAnimeCommand command)
        {
            
            try
            {
                var result = await _mediator.Send(command);
                if (!result)
                    return NotFound("Anime not found");
                return Ok("Anime updated successfullly");
            }
            catch(Exception)
            {
                return NotFound("Anime not found");
            }

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnime(Guid id)
        {
            var success = await _mediator.Send(new DeleteAnimeCommand(id)); 
            if (success == "Wrong ID. Please try again.")
                return NoContent();

            return Ok(success);
        }


    }
}
