using AnimeLibrary.Application.DTOs;
using MediatR;

namespace AnimeLibrary.Application.Features.Animes.Queries
{
    // Query to search animes by partial title
    public class SearchAnimeByTitleQuery : IRequest<List<SearchAnimeDto>>
    {

        public required string Title { get; set; }

    }
}