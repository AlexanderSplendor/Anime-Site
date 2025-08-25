using AnimeLibrary.Application.DTOs;
using AnimeLibrary.Application.Interfaces;
using AnimeLibrary.Domain;
using AnimeLibrary.Domain.Entities;
using MediatR;

namespace AnimeLibrary.Application.Features.Animes.Commands.Delete
{
    public class DeleteAnimeCommandHandler : IRequestHandler<DeleteAnimeCommand, string>
    {
        private readonly IAnimeRepository _animeRepository;

        public DeleteAnimeCommandHandler(IAnimeRepository animeRepository)
        {
            _animeRepository = animeRepository; // Inject repository interface
        }

        public async Task<string> Handle(DeleteAnimeCommand request, CancellationToken cancellationToken)
        {
            // First check if the anime exists
            var anime = await _animeRepository.GetAnimeByIdAsync(request.Id);
            if (anime is null)
            {
                return "Wrong ID. Please try again.";
            }

            // Perform the deletion
            await _animeRepository.DeleteAsync(request.Id);
            return "Anime deleted successfully.";

        }
    }

   
}
