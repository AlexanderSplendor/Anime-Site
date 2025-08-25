using AnimeLibrary.Domain.Enums;

namespace AnimeLibrary.Domain.Entities
{
    public class Anime
    {

        public Anime() 
        {
            Id = Guid.NewGuid();
        } 

        public Guid Id { get;  private set; }
        public string Title { get;  set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public AnimeCategory Category { get; set; }
        public AnimeGenre Genre { get; set; }

        // Home category flags
        public bool IsTrending { get; set; }
        public bool IsMostPopular { get; set; }
        public bool IsTopAiring { get; set; }
        public bool IsFavorite { get; set; }
        public bool IsLatestCompleted { get; set; }


       
    }

}
