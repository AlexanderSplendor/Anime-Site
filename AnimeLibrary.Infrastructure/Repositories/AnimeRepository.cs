using AnimeLibrary.Application.Interfaces;
using AnimeLibrary.Domain.Entities;
using AnimeLibrary.Domain.Enums;
using AnimeLibrary.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;

namespace AnimeLibrary.Infrastructure.Repositories
{
    public class AnimeRepository : IAnimeRepository
    {
        private readonly AppDbContext _context;
        public AnimeRepository(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task<List<Anime>> GetAllAnimeAsync() =>
            await _context.Animes.ToListAsync();

        public async Task<Anime?> GetAnimeByIdAsync(Guid id) =>
            await _context.Animes.FindAsync(id);

        public async Task<Anime> AddSync(Anime anime)
        {
            _context.Animes.Add(anime);
            await _context.SaveChangesAsync();
            return anime;
        }

        public async Task<Anime> UpdateSync(Anime anime)
        {
            _context.Animes.Update(anime);
            await _context.SaveChangesAsync();
            return anime;
        }

        public async Task DeleteAsyn(Guid id)
        {
            var anime = await _context.Animes.FindAsync(id);
            if (anime != null)
            {
                _context.Animes.Remove(anime);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Anime>> GetAnimesByCategoryAsync(AnimeCategory category) =>
            await _context.Animes
                .Where(a => a.Category == category)
                .ToListAsync();

        public async Task<List<Anime>> GetAnimesByGenreAsync(AnimeGenre genre) =>
            await _context.Animes
                .Where(a => a.Genre == genre)
                .ToListAsync();

        public async Task<List<Anime>> GetAllAnimesAsync()
        {
            return await _context.Animes.ToListAsync();
        }

        public async Task<Anime> UpdateAsync(Anime anime)
        {
            var existingAnime = await _context.Animes.FindAsync(anime.Id);
            if (existingAnime == null)
                throw new InvalidOperationException($"Anime with ID {anime.Id} not found.");

            existingAnime.Title = anime.Title;
            existingAnime.Description = anime.Description;
            existingAnime.Category = anime.Category;
            existingAnime.Genre = anime.Genre;
            existingAnime.ReleaseDate = anime.ReleaseDate;

            await _context.SaveChangesAsync();
            return existingAnime;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var anime = await _context.Animes.FindAsync(id);
            if (anime == null)
                return false;

            _context .Animes.Remove(anime);
            await _context .SaveChangesAsync();
            return true;

        }

        public async Task<List<Anime>> SearchByTitleSync(string title)
        {
            return await _context.Animes
                .Where(a => a.Title.ToLower().Contains(title.ToLower()))
                .ToListAsync();
        }
    }
}
