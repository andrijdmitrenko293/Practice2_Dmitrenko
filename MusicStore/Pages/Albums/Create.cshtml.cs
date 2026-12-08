using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Pages_Albums
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["ArtistId"] = new SelectList(_context.Artists, "Id", "Name");
            return Page();
        }

        [BindProperty]
        public Album Album { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["ArtistId"] = new SelectList(_context.Artists, "Id", "Name");
                return Page();
            }

            _context.Albums.Add(Album);
            await _context.SaveChangesAsync();
            TempData["Message"] = $"Альбом «{Album.Title}» додано.";

            return RedirectToPage("./Index");
        }
    }
}