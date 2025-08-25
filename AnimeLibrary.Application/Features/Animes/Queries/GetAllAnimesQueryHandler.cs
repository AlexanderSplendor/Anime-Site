using AnimeLibrary.Application.DTOs;
using AnimeLibrary.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeLibrary.Application.Features.Animes.Queries
{
    // This class handles the logic for retrieving all anime entries when requested.
    public class GetAllAnimesQueryHandler : IRequestHandler<GetAllAnimeQuery, List<AnimeDto>>
    {
        private readonly IAnimeRepository _animeRepository;
            // Constructor to inject the repository dependency
            public GetAllAnimesQueryHandler(IAnimeRepository animeRepository)
            {
                _animeRepository = animeRepository;
            }
    
            // Method to handle the request and return a list of AnimeDto
            public async Task<List<AnimeDto>> Handle(GetAllAnimeQuery request, CancellationToken cancellationToken)
            {
                // Fetch all anime entries from the repository
                var animes = await _animeRepository.GetAllAnimesAsync();
    
                // Map the entities to DTOs and return them
                return animes.Select(anime => new AnimeDto
                {
                    Id = anime.Id,
                    Title = anime.Title,
                    Description = anime.Description,
                    ReleaseDate = anime.ReleaseDate,
                    Category = anime.Category,
                    Genre = anime.Genre,
                    IsTrending = anime.IsTrending,
                    IsMostPopular = anime.IsMostPopular,
                    IsTopAiring = anime.IsTopAiring,
                    IsFavorite = anime.IsFavorite,
                    IsLatestCompleted = anime.IsLatestCompleted
                }).ToList();
        }


    }
}
