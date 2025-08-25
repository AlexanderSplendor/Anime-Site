using AnimeLibrary.Application.DTOs;
using AnimeLibrary.Application.Interfaces;
using AnimeLibrary.Domain;
using AnimeLibrary.Domain.Exceptions;
using MediatR;


namespace AnimeLibrary.Application.Features.Animes.Commands.Update
{
    public class UpdateAnimeCommandHandler : IRequestHandler<UpdateAnimeCommand, bool>
    {
        private readonly IAnimeRepository _animeRepository;

        public UpdateAnimeCommandHandler(IAnimeRepository animeRepository)
        {
            _animeRepository = animeRepository;
        }

        public async Task<bool> Handle(UpdateAnimeCommand request, CancellationToken cancellationToken)
        {
            var anime = await _animeRepository.GetAnimeByIdAsync(request.Id);

            if (anime is null)
            {
                throw new AnimeNotFoundException(request.Id);
            }

            // Update anime fields
            anime.Title = request.Title;
            anime.Description = request.Description;
            anime.Genre = request.Genre;
            anime.Category = request.Category;
            anime.ReleaseDate = request.ReleaseDate;
            anime.IsTrending = request.IsTrending;
            anime.IsMostPopular = request.IsMostPopular;
            anime.IsTopAiring = request.IsTopAiring;
            anime.IsFavorite = request.IsFavorite;
            anime.IsLatestCompleted = request.IsLatestCompleted;

            await _animeRepository.UpdateAsync(anime);
            return true;

            //return new AnimeDto
            //{
            //    Id = anime.Id,
            //    Title = anime.Title,
            //    Description = anime.Description,
            //    Genre = anime.Genre,
            //    Category = anime.Category,
            //    ReleaseDate = anime.ReleaseDate,
            //     IsTrending = anime.IsTrending,
            //    IsMostPopular = anime.IsMostPopular,
            //    IsTopAiring = anime.IsTopAiring,
            //    IsFavorite = anime.IsFavorite,
            //    IsLatestCompleted = anime.IsLatestCompleted

            //};

        }
    }
}
