namespace MusicApp.Models
{
    public class Artist
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string LastName { get; set; }

        public int CountryId { get; set; }

        public Country Country { get; set; }

        public List<Album> Albums { get; set; } = new();
    }
}