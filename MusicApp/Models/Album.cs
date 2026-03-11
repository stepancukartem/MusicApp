namespace MusicApp.Models
{
    public class Album
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Year { get; set; }

        public int Rating { get; set; }

        public string Cover { get; set; }

        public int ArtistId { get; set; }

        public Artist Artist { get; set; }

        public int GenreId { get; set; }

        public Genre Genre { get; set; }

        public List<Track> Tracks { get; set; }
    }
}