using AnimeLibrary.Application.DTOs;
using MediatR;
using AnimeLibrary.Application.Interfaces;
using AnimeLibrary.Domain.Entities;

namespace AnimeLibrary.Application.Features.Animes.Commands.Create
{
    // Handles the creation of a new anime
    public class CreateAnimeCommandHandler : IRequestHandler<CreateAnimeCommand, AnimeDto>
    {
        private readonly IAnimeRepository _animeRepository;
        
        public CreateAnimeCommandHandler(IAnimeRepository animeRepository)
        {
            _animeRepository = animeRepository; // Inject repository interface
        }

        public async Task<AnimeDto> Handle(CreateAnimeCommand request, CancellationToken cancellationToken)
        {
            // Create a new anime domain object from the request data
            var anime = new Anime
            {
                Title = request.Title,
                Description = request.Description,
                Genre = request.Genre,
                Category = request.Category,
                ReleaseDate = request.ReleaseDate
            };

            // Save the new anime to the repository
            var createdAnime = await _animeRepository.AddSync(anime);

            //Returns a DTO representation of the created anime or animedto to caller
            return new AnimeDto
            {
                Id = createdAnime.Id,
                Title = createdAnime.Title,
                Description = createdAnime.Description,
                Genre = createdAnime.Genre,
                Category = createdAnime.Category,
                ReleaseDate = createdAnime.ReleaseDate,
                 IsTrending = createdAnime.IsTrending,
                IsMostPopular = createdAnime.IsMostPopular,
                IsTopAiring = createdAnime.IsTopAiring,
                IsFavorite = createdAnime.IsFavorite,
                IsLatestCompleted = createdAnime.IsLatestCompleted
            };
        }
    }
    

}
