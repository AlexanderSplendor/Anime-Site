using AnimeLibrary.Application.DTOs;
using AnimeLibrary.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeLibrary.Application.Features.Animes.Commands.Create
{
    // ICommand to request the creation of a new anime
    public record class CreateAnimeCommand : IRequest<AnimeDto>
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }

        public AnimeCategory Category { get; set; }
        public AnimeGenre Genre { get; set; }

        public bool IsTrending { get; set; }
        public bool IsMostPopular { get; set; }
        public bool IsTopAiring { get; set; }
        public bool IsFavorite { get; set; }
        public bool IsLatestCompleted { get; set; }
    }
}
