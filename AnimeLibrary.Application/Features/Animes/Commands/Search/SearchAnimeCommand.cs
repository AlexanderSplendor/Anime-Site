using AnimeLibrary.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeLibrary.Application.Features.Animes.Commands.Search
{
    internal class SearchAnimeCommand : IRequest<AnimeDto>
    {

    }
}
