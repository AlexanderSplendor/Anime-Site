using AnimeLibrary.Application.DTOs;
using MediatR;

namespace AnimeLibrary.Application.Features.Animes.Commands.Create
{
    public class CreateMultipleAnimeCommand : IRequest<List<AnimeDto>>
    {
        public List<AnimeDto> Anime { get; set; }

        public CreateMultipleAnimeCommand(List<AnimeDto> animes)
        {
            Anime = animes;

        }

    }
}
