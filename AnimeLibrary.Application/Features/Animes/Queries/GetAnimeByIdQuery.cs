using AnimeLibrary.Application.DTOs;
using MediatR;
using System;

namespace AnimeLibrary.Application.Features.Animes.Queries
{
    // Query to fetch a single anime by its ID
    public class GetAnimeByIdQuery : IRequest<AnimeDto?>
    {
        public Guid Id { get; set; }

        public GetAnimeByIdQuery(Guid id)
        {
            Id = id;
        }
    }

}

