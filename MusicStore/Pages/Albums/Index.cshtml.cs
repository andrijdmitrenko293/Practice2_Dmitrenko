using Microsoft.AspNetCore.Mvc.RazorPages;
using MusicStore.Models;

namespace MusicStore.Pages.Albums;

public class IndexModel : PageModel
{
    public List<Album> Albums { get; private set; } = new();
    public void OnGet()
    {
        Albums = new List<Album>
        {
            new() { Id = 1, Title = "A Night at the Opera", ArtistName = "Queen", Year = 1975, Genre = "Рок", Price = 650m },
            new() { Id = 2, Title = "The Dark Side of the Moon", ArtistName = "Pink Floyd", Year = 1973, Genre = "Рок", Price = 720m },
            new() { Id = 3, Title = "Thriller", ArtistName = "Michael Jackson", Year = 1982, Genre = "Поп", Price = 580m },
            new() { Id = 4, Title = "Kind of Blue", ArtistName = "Miles Davis", Year = 1959, Genre = "Джаз", Price = 600m },
            new() { Id = 5, Title = "Nevermind", ArtistName = "Nirvana", Year = 1991, Genre = "Рок", Price = 540m },
            new() { Id = 6, Title = "Земля", ArtistName = "Океан Ельзи", Year = 2013, Genre = "Рок", Price = 480m },
            new() { Id = 7, Title = "Random Access Memories", ArtistName = "Daft Punk", Year = 2013, Genre = "Електроніка", Price = 690m },
            new() { Id = 8, Title = "21", ArtistName = "Adele", Year = 2011, Genre = "Поп", Price = 520m },
            new() { Id = 9, Title = "Abbey Road", ArtistName = "The Beatles", Year = 1969, Genre = "Рок", Price = 750m }
        };
    }
}