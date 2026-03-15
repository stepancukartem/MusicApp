namespace MusicApp.Models
{
    public class Country
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public List<Artist> Artists { get; set; } = new();
    }
}
