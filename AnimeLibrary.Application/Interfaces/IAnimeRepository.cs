using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AnimeLibrary.Domain.Entities;
using AnimeLibrary.Domain.Enums;

namespace AnimeLibrary.Application.Interfaces
{
    public interface IAnimeRepository
    {
        
        Task<List<Anime>> GetAllAnimesAsync(); // get all the animes from the repository
        Task<Anime?> GetAnimeByIdAsync(Guid id); // get an anime by its unique identifier
        Task<Anime> AddSync(Anime anime); // add a new anime to the repository synchronously
        Task<Anime> UpdateAsync(Anime anime); // update an existing anime in the repository
        Task<bool> DeleteAsync(Guid id); // delete an anime by its unique identifier

        Task<List<Anime>> GetAnimesByCategoryAsync(AnimeCategory category); // get animes by their category
        Task<List<Anime>> GetAnimesByGenreAsync(AnimeGenre genre); // get animes by their genre
        Task<List<Anime>> SearchByTitleSync(string title); // search for animes by title synchronously
        
    }
}
