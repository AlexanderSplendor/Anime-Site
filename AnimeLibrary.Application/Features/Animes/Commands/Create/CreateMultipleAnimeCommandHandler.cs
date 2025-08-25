using AnimeLibrary.Application.DTOs;
using AnimeLibrary.Application.Interfaces;
using AnimeLibrary.Domain.Entities;

using MediatR;

namespace AnimeLibrary.Application.Features.Animes.Commands.Create
{
    public class CreateMultipleAnimeCommandHandler : IRequestHandler<CreateMultipleAnimeCommand, List<AnimeDto>>
    {
        private readonly IAnimeRepository _animeRepository;

        public CreateMultipleAnimeCommandHandler(IAnimeRepository animeRepository)
        {
            _animeRepository = animeRepository ?? throw new ArgumentNullException(nameof(animeRepository));
        }

        public async Task<List<AnimeDto>> Handle(CreateMultipleAnimeCommand request, CancellationToken cancellationToken)
        {
            var result = new List<AnimeDto>();

            foreach (var dto in request.Anime)
            {
                var anime = new Anime
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    Category = dto.Category,
                    Genre = dto.Genre,
                    ReleaseDate = dto.ReleaseDate
                };

                var added = await _animeRepository.AddSync(anime);

                result.Add(new AnimeDto 
                {
                    Id = added.Id,
                    Title = added.Title,
                    Description = added.Description,
                    Genre = added.Genre,
                    Category = added.Category,
                    ReleaseDate = added.ReleaseDate
                });
            }

            return result;
        }
    }
}
