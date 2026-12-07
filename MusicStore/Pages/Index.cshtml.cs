using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;

namespace MusicStore.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public int AlbumsCount { get; private set; }
    public int ArtistsCount { get; private set; }

    public async Task OnGetAsync()
    {
        AlbumsCount = await _context.Albums.CountAsync();
        ArtistsCount = await _context.Artists.CountAsync();
    }
}