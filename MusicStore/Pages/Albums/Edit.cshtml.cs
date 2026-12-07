using Microsoft.AspNetCore.Mvc.RazorPages;
using MusicStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicStore.Data;

namespace MusicStore.Pages.Albums
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public Album Album { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var album = await _context.Albums.FindAsync(id);
            if (album == null) return NotFound();

            Album = album;
            LoadArtists();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                LoadArtists();
                return Page();
            }

            _context.Albums.Update(Album);
            await _context.SaveChangesAsync();
            TempData["Message"] = $"Альбом «{Album.Title}» оновлено.";
            return RedirectToPage("Index");
        }
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        private void LoadArtists()
        {
            ViewData["Artists"] = new SelectList(
                _context.Artists.OrderBy(a => a.Name), "Id", "Name");
        }
    }
}