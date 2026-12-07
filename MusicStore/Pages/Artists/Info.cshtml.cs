using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Pages.Artists;

public class InfoModel : PageModel
{
    private readonly AppDbContext _context;

    public InfoModel(AppDbContext context)
    {
        _context = context;
    }

    public Artist? Artist { get; private set; }

    public async Task OnGetAsync(string? artist)
    {
        if (!string.IsNullOrWhiteSpace(artist))
        {
            Artist = await _context.Artists
                .Include(a => a.Albums)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Name == artist);
        }
    }
}