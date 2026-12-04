using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MusicStore.Models;

namespace MusicStore.Pages.Albums
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Album Album { get; set; } = new Album() { Year = DateTime.Now.Year };
        public List<string> Genres { get; } = new List<string> { "Rock", "Pop", "Jazz", "Classical", "Electronic" };

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(Album.Title))
                ModelState.AddModelError("Album.Title", "Вкажіть назву альбому.");
            if (string.IsNullOrWhiteSpace(Album.ArtistName))
                ModelState.AddModelError("Album.ArtistName", "Вкажіть виконавця.");
            if (Album.Year < 1900 || Album.Year > DateTime.Now.Year)
                ModelState.AddModelError("Album.Year", $"Рік має бути від 1900 до {DateTime.Now.Year}.");
            if (Album.Price <= 0)
                ModelState.AddModelError("Album.Price", "Ціна має бути більшою за нуль.");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            AlbumStore.Add(Album);
            TempData["Message"] = $"Альбом «{Album.Title}» додано.";
            return RedirectToPage("Index");
        }
    }
}