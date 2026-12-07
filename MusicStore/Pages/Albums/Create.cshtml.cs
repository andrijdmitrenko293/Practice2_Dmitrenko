using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MusicStore.Models;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MusicStore.Pages.Albums
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Album Album { get; set; } = new Album() { Year = DateTime.Now.Year };
        public List<string> Genres { get; } = new List<string> { "Rock", "Pop", "Jazz", "Classical", "Electronic" };

        public async Task OnGetAsync()
        {
            await LoadArtistsAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadArtistsAsync();
                return Page();
            }

            _context.Albums.Add(Album);
            await _context.SaveChangesAsync();
            TempData["Message"] = $"Альбом «{Album.Title}» додано.";
            return RedirectToPage("Index");
        }
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        private async Task LoadArtistsAsync()
        {
            var artists = await _context.Artists
                .OrderBy(a => a.Name)
                .ToListAsync();
            ViewData["Artists"] = new SelectList(artists, "Id", "Name");
        }
    }
}