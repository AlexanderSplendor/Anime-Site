using AnimeLibrary.Application.DTOs;
using AnimeLibrary.Application.Interfaces;
using MediatR;

namespace AnimeLibrary.Application.Features.Animes.Queries
{
    // Handles searching anime by title query
    public class SearchAnimeByTitleQueryHandler : IRequestHandler<SearchAnimeByTitleQuery, List<SearchAnimeDto>>
    {
        private readonly IAnimeRepository _animeRepository;

        public SearchAnimeByTitleQueryHandler(IAnimeRepository animeRepository)
        {
            _animeRepository = animeRepository;
        }

        public async Task<List<SearchAnimeDto>> Handle(SearchAnimeByTitleQuery request, CancellationToken cancellationToken)
        {
            var results = await _animeRepository.SearchByTitleSync(request.Title);

            return results.Select(anime => new SearchAnimeDto
            {
                Id = anime.Id,
                Title = anime.Title,
                Description = anime.Description,
                ReleaseDate = anime.ReleaseDate
            }).ToList();
        }
    }
}


