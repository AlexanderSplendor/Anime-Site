using AnimeLibrary.Application.DTOs;
using MediatR;

namespace AnimeLibrary.Application.Features.Animes.Queries
{

    // Query request class to get all anime entries
    // It will tell mediatR to return a list of AnimeDto objects
    public class GetAllAnimeQuery : IRequest<List<AnimeDto>>
    {
        // No properties needed beacuse we are fetching all animes
    }
}
