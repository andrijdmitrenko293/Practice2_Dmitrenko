using Microsoft.AspNetCore.Mvc.RazorPages;
using MusicStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace MusicStore.Pages.Albums
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public Album Album { get; set; } = default!;

        public IActionResult OnGet(int id)
        {
            var album = AlbumStore.Find(id);
            if (album == null)
            {
                return NotFound();
            }
            Album = album;
            return Page();
        }
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            // Перевірка наявності іншого альбому з такою ж назвою та виконавцем
            bool exists = AlbumStore.GetAll().Any(a =>
            a.Id != Album.Id &&
            a.Title.Equals(Album.Title.Trim(), StringComparison.OrdinalIgnoreCase) &&
            a.ArtistName.Equals(Album.ArtistName.Trim(), StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                ModelState.AddModelError(string.Empty, "Інший альбом із такою назвою та виконавцем уже існує.");
                return Page();
            }

            // Оновлення альбому
            AlbumStore.Update(Album);
            TempData["Message"] = $"Альбом «{Album.Title}» оновлено.";
            return RedirectToPage("./Index");
        }
    }
}