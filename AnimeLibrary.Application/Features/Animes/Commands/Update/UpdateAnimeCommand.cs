using AnimeLibrary.Domain.Enums;
using AnimeLibrary.Application.DTOs;
using MediatR;

namespace AnimeLibrary.Application.Features.Animes.Commands.Update
{
    public class UpdateAnimeCommand : IRequest<bool>
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public AnimeGenre Genre { get; set; }
        public AnimeCategory Category { get; set; }
        public DateTime ReleaseDate { get; set; }
        public bool IsTrending { get; set; }
        public bool IsMostPopular { get; set; }
        public bool IsTopAiring { get; set; }
        public bool IsFavorite { get; set; }
        public bool IsLatestCompleted { get; set; }
    }
}
