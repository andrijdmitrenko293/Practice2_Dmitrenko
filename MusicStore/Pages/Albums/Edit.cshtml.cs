using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Pages_Albums
{
    public class EditModel : PageModel
    {
        private readonly MusicStore.Data.AppDbContext _context;

        public EditModel(MusicStore.Data.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Album Album { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            var album = await _context.Albums.FirstOrDefaultAsync(m => m.Id == id);
            if (album == null) return NotFound();
            Album = album;
            ViewData["ArtistId"] = new SelectList(_context.Artists, "Id", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var albumToUpdate = await _context.Albums.FindAsync(id);
            if (albumToUpdate == null) return NotFound();

            _context.Entry(albumToUpdate).Property(a => a.RowVersion).OriginalValue = Album.RowVersion;

            if (!await TryUpdateModelAsync(albumToUpdate, "Album",
                a => a.Title, a => a.Year, a => a.TrackCount, a => a.Genre, a => a.Price, a => a.ArtistId))
            {
                ViewData["ArtistId"] = new SelectList(_context.Artists, "Id", "Name", albumToUpdate.ArtistId);
                return Page();
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Message"] = $"Альбом «{albumToUpdate.Title}» оновлено.";
                return RedirectToPage("./Index");
            }
            catch (DbUpdateConcurrencyException)
            {
                ModelState.AddModelError(string.Empty,
                    "Запис уже змінив інший користувач. Перезавантажте сторінку.");
                ViewData["ArtistId"] = new SelectList(_context.Artists, "Id", "Name", albumToUpdate.ArtistId);
                return Page();
            }
        }

        private bool AlbumExists(int id)
        {
            return _context.Albums.Any(e => e.Id == id);
        }
    }
}
