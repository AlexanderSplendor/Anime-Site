using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeLibrary.Application.DTOs
{
    public class MultipleAnimeDto
    {
        public List<AnimeDto> Animes { get; set; } = [];
    }
}
