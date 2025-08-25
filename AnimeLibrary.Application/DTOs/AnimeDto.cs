using AnimeLibrary.Domain.Entities;
using AnimeLibrary.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeLibrary.Application.DTOs
{
    public class AnimeDto
    {
        public Guid Id { get; set; } // Unique identifier for the anime
        public string Title { get; set; } = string.Empty; // Title of the anime
        public string Description { get; set; } = string.Empty; // Description of the anime
        public DateTime ReleaseDate { get; set; } // Release date of the anime

        public AnimeCategory Category { get; set; } // Enum representing the category of the anime
        public AnimeGenre Genre { get; set; } // Enum representing the genre of the anime

        public bool IsTrending { get; set; }
        public bool IsMostPopular { get; set; }
        public bool IsTopAiring { get; set; }
        public bool IsFavorite { get; set; }
        public bool IsLatestCompleted { get; set; }

    }
}
