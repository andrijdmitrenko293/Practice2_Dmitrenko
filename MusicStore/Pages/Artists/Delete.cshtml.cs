using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Pages_Artists
{
    public class DeleteModel : PageModel
    {
        private readonly MusicStore.Data.AppDbContext _context;

        public DeleteModel(MusicStore.Data.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Artist Artist { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var artist = await _context.Artists.FirstOrDefaultAsync(m => m.Id == id);

            if (artist is not null)
            {
                Artist = artist;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var artist = await _context.Artists.FindAsync(id);
            if (artist != null)
            {
                if (await _context.Albums.AnyAsync(a => a.ArtistId == id))
                {
                    ModelState.AddModelError(string.Empty,
                        "Неможливо видалити виконавця, оскільки в каталозі є його альбоми.");
                    Artist = artist;
                    return Page();
                }

                Artist = artist;
                _context.Artists.Remove(Artist);
                await _context.SaveChangesAsync();
                TempData["Message"] = $"Виконавця «{Artist.Name}» видалено.";
            }

            return RedirectToPage("./Index");
        }
    }
}
