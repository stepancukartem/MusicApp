using Microsoft.EntityFrameworkCore;
using MusicApp.Data;
using MusicApp.Models;

namespace MusicApp.Services
{
    public class MusicService
    {
        private readonly MusicDbContext _context;

        public MusicService(MusicDbContext context)
        {
            _context = context;
        }
        public void TracksAboveAverage(int albumId)
        {

            var avg = _context.Tracks
                .Where(t => t.AlbumId == albumId)
                .Average(t => t.ListenCount);

            var tracks = _context.Tracks
                .Where(t => t.AlbumId == albumId && t.ListenCount > avg)
                .ToList();

            Console.WriteLine($"Треки альбому {albumId} з прослуховуванням більше середнього ({avg}):");
            foreach (var track in tracks)
                Console.WriteLine($"{track.Name} - {track.ListenCount} прослуховувань");
        }
    }
}