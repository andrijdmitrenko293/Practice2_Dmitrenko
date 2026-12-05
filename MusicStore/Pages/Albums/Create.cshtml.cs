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
            if (!ModelState.IsValid)
            {
                return Page();
            }

            bool exists = AlbumStore.GetAll().Any(a =>
                a.Title.Equals(Album.Title.Trim(), StringComparison.OrdinalIgnoreCase) &&
                a.ArtistName.Equals(Album.ArtistName.Trim(), StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                ModelState.AddModelError(string.Empty, "Альбом із такою назвою та виконавцем уже існує.");
                return Page();
            }

            AlbumStore.Add(Album);
            TempData["Message"] = $"Альбом «{Album.Title}» додано.";
            return RedirectToPage("Index");
        }
    }
}