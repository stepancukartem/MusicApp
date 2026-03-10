using MusicApp.Data;
using MusicApp.Models;

var db = new MusicDbContext();

var country = new Country { Name = "USA" };

var artist = new Artist
{
    Name = "Linkin",
    LastName = "Park",
    Country = country
};

var genre = new Genre { Name = "Rock" };

var album = new Album
{
    Name = "Hybrid Theory",
    Year = 2000,
    Genre = genre,
    Artist = artist,
    Cover = "hybrid.jpg"
};

var track1 = new Track
{
    Name = "In The End",
    Duration = 216,
    Album = album
};

var track2 = new Track
{
    Name = "Crawling",
    Duration = 209,
    Album = album
};

var category = new Category { Name = "Favorites" };

var playlist = new Playlist
{
    Name = "My Playlist",
    Category = category,
    Cover = "playlist.jpg",
    Tracks = new List<Track> { track1, track2 }
};

db.Countries.Add(country);
db.Artists.Add(artist);
db.Genres.Add(genre);
db.Albums.Add(album);
db.Tracks.AddRange(track1, track2);
db.Categories.Add(category);
db.Playlists.Add(playlist);

db.SaveChanges();

Console.WriteLine("Database created");