using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AnimeLibrary.Domain.Enums;

namespace AnimeLibrary.Application.DTOs
{
    public class SearchAnimeDto

    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public required string Description { get; set; }
        public DateTime ReleaseDate { get; set; }
    }
}
