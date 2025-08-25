using AnimeLibrary.Application.DTOs;
using MediatR;

namespace AnimeLibrary.API.Controllers
{
    internal class DeleteAnimeController : IRequest<AnimeDto>
    {
        private Guid id;

        public DeleteAnimeController(Guid id)
        {
            this.id = id;
        }
    }
}