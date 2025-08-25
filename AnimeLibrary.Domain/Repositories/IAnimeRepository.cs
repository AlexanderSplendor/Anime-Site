using AnimeLibrary.Domain.Entities;
using AnimeLibrary.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AnimeLibrary.Domain.Repositories
{
    public interface IAnimeRepository
    {
        
        Task<List<Anime>> GetAllAnimesAsync();
        Task<Anime?> GetAnimeByIdAsync(Guid id);
        Task AddSync(Anime anime);
        Task UpdateAsync(Anime anime);
        Task DeleteAsync(Guid id);

        Task<List<Anime>> GetAnimesByCategoryAsync(AnimeCategory category);
        Task<List<Anime>> GetAnimesByGenreAsync(AnimeGenre genre);
        Task<List<Anime>> SearchByTitleAsync(string query);
        
    }
}
