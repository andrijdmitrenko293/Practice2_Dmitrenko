using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Pages.Artists;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Artist> Artists { get; private set; } = new();

    [BindProperty]
    public Artist NewArtist { get; set; } = new();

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

        _context.Artists.Add(NewArtist);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Виконавця «{NewArtist.Name}» додано.";
        return RedirectToPage();
    }

    private async Task LoadArtistsAsync()
    {
        Artists = await _context.Artists
            .Include(a => a.Albums)
            .OrderBy(a => a.Name)
            .AsNoTracking()
            .ToListAsync();
    }
}