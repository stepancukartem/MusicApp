namespace MusicApp.Models
{
    public class Playlist
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Cover { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; }

        public List<Track> Tracks { get; set; } = new();
    }
}