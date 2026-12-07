using Microsoft.EntityFrameworkCore;
using MusicStore.Models;

namespace MusicStore.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Album> Albums => Set<Album>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Унікальний індекс на комбінацію Title та ArtistId в таблиці Album
        modelBuilder.Entity<Album>()
             .HasIndex(x => new { x.Title, x.ArtistId })
             .IsUnique();
        // Встановлення зв'язку між Album та Artist
        modelBuilder.Entity<Album>()
            .HasOne(a => a.Artist)
            .WithMany(ar => ar.Albums)
            .HasForeignKey(a => a.ArtistId)
            .OnDelete(DeleteBehavior.Restrict);

        //Список виконавців для початкових даних
        modelBuilder.Entity<Artist>().HasData(
            new Artist { Id = 1, Name = "Queen", Country = "Велика Британія" },
            new Artist { Id = 2, Name = "Океан Ельзи", Country = "Україна" },
            new Artist { Id = 3, Name = "Pink Floyd", Country = "Велика Британія" }
        );
        //Список альбомів для початкових даних
        modelBuilder.Entity<Album>().HasData(
            new Album { Id = 1, Title = "A Night at the Opera", Year = 1975, Genre = "Рок", Price = 650m, ArtistId = 1 },
            new Album { Id = 2, Title = "The Game", Year = 1980, Genre = "Рок", Price = 580m, ArtistId = 1 },
            new Album { Id = 3, Title = "Innuendo", Year = 1991, Genre = "Рок", Price = 620m, ArtistId = 1 },
            new Album { Id = 4, Title = "Суперсиметрія", Year = 2003, Genre = "Рок", Price = 450m, ArtistId = 2 },
            new Album { Id = 5, Title = "Gloria", Year = 2005, Genre = "Рок", Price = 480m, ArtistId = 2 },
            new Album { Id = 6, Title = "Земля", Year = 2013, Genre = "Рок", Price = 520m, ArtistId = 2 },
            new Album { Id = 7, Title = "Без меж", Year = 2016, Genre = "Рок", Price = 500m, ArtistId = 2 },
            new Album { Id = 8, Title = "The Dark Side of the Moon", Year = 1973, Genre = "Прогресивний рок", Price = 750m, ArtistId = 3 },
            new Album { Id = 9, Title = "Wish You Were Here", Year = 1975, Genre = "Прогресивний рок", Price = 720m, ArtistId = 3 },
            new Album { Id = 10, Title = "The Wall", Year = 1979, Genre = "Прогресивний рок", Price = 800m, ArtistId = 3 }
        );
    }
}
