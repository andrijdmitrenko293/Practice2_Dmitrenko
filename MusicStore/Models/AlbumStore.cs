namespace MusicStore.Models;

public static class AlbumStore
{
    private static readonly List<Album> _albums = new()
   {
        new() { Id = 1, Title = "A Night at the Opera", ArtistName = "Queen", Year = 1975, Genre = "Рок", Price = 650m },
        new() { Id = 2, Title = "The Dark Side of the Moon", ArtistName = "Pink Floyd", Year = 1973, Genre = "Рок", Price = 720m },
        new() { Id = 3, Title = "Thriller", ArtistName = "Michael Jackson", Year = 1982, Genre = "Поп", Price = 580m },
        new() { Id = 4, Title = "Kind of Blue", ArtistName = "Miles Davis", Year = 1959, Genre = "Джаз", Price = 600m },
        new() { Id = 5, Title = "Nevermind", ArtistName = "Nirvana", Year = 1991, Genre = "Рок", Price = 540m },
        new() { Id = 6, Title = "Земля", ArtistName = "Океан Ельзи", Year = 2013, Genre = "Рок", Price = 480m },
        new() { Id = 7, Title = "Random Access Memories", ArtistName = "Daft Punk", Year = 2013, Genre = "Електроніка", Price = 690m },
        new() { Id = 8, Title = "21", ArtistName = "Adele", Year = 2011, Genre = "Поп", Price = 520m }
   };
    private static int _nextId = 9;

    public static List<Album> GetAll() => _albums.ToList(); //Повертає копію списку альбомів, щоб уникнути зовнішніх змін у внутрішньому списку

    public static Album? Find(int id) => _albums.FirstOrDefault(a => a.Id == id); //Повертає альбом за його ідентифікатором або null, якщо альбом не знайдено

    public static void Add(Album album)
    {
        album.Id = _nextId++;
        _albums.Add(album);
    }

    public static bool Remove(int id)
    {
        var album = Find(id);
        return album != null && _albums.Remove(album);
    }
    public static void Update(Album updated)
    {
        var existing = Find(updated.Id);
        if (existing == null) return;
        existing.Title = updated.Title;
        existing.ArtistName = updated.ArtistName;
        existing.Year = updated.Year;
        existing.Genre = updated.Genre;
        existing.Price = updated.Price;
    }
}