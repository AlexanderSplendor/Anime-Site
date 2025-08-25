using AnimeLibrary.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace AnimeLibrary.API.Controllers
{
    public class UpdateAnimeController
    {
        public Guid Id { get; set; } // Add the missing 'Id' property
        public required string Title { get; set; } // Example additional property
        public required string Description { get; set; } // Example additional property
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