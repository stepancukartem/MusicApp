namespace MusicApp.Models
{
    public class Album
    {

            public int Id { get; set; }
            public string Name { get; set; } = "";

            public int Year { get; set; }

            public string? Cover { get; set; } 

            public double Rating { get; set; }

            public int ArtistId { get; set; }
            public Artist Artist { get; set; } = null!;

            public int GenreId { get; set; }
            public Genre Genre { get; set; } = null!;

            public List<Track> Tracks { get; set; } = new();
        }
}