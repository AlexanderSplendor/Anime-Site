using AnimeLibrary.Application.DTOs;
using AnimeLibrary.Application.Interfaces;
using AnimeLibrary.Domain.Entities;
using MediatR;

namespace AnimeLibrary.Application.Features.Animes.Queries
{
    // Handles the GetAnimeByIdQuery logic
    public class GetAnimeByIdQueryHandler : IRequestHandler<GetAnimeByIdQuery, AnimeDto?>
    {
        private readonly IAnimeRepository _animeRepository;

        public GetAnimeByIdQueryHandler(IAnimeRepository animeRepository)
        {
            _animeRepository = animeRepository;
        }

        public async Task<AnimeDto?> Handle(GetAnimeByIdQuery request, CancellationToken cancellationToken)
        {
            var anime = await _animeRepository.GetAnimeByIdAsync(request.Id);

            if (anime == null) return null;

            return new AnimeDto
            {
                Id = anime.Id,
                Title = anime.Title,
                Description = anime.Description,
                Genre = anime.Genre,
                Category = anime.Category,
                ReleaseDate = anime.ReleaseDate
            };
        }
    }
}
