
namespace MusicApp.Models
{
    public class Track
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public int Duration { get; set; }   

        public double Rating { get; set; }
        public int ListenCount { get; set; }
        public string? Lyrics { get; set; }

        public int AlbumId { get; set; }
        public Album Album { get; set; } = null!;
    }
}