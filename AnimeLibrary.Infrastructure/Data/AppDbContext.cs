using Microsoft.EntityFrameworkCore;
using AnimeLibrary.Domain.Entities; // Assuming Anime is defined in this namespace
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeLibrary.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        
        public DbSet<Anime> Animes { get; set; }
    }
}
