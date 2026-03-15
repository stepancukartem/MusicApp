using Microsoft.EntityFrameworkCore;
using MusicApp.Models;




namespace MusicApp.Data
{
    public class MusicDbContext : DbContext


    {
        public DbSet<Album> Albums { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<Country> Countries { get; set; }

        public DbSet<Artist> Artists { get; set; }

        public DbSet<Genre> Genres { get; set; }

        
        public DbSet<Playlist> Playlists { get; set; }

        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
            @"Server=(localdb)\mssqllocaldb;Database=MusicDB;Trusted_Connection=True;");
        }
    }
}