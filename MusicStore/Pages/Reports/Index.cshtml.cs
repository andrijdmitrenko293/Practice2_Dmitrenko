using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;

namespace MusicStore.Pages.Reports;

public record ArtistStat(string Name, int AlbumCount, decimal AveragePrice, decimal TotalValue);

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<ArtistStat> Stats { get; set; } = new();

    public async Task OnGetAsync()
    {
        Stats = await _context.Artists
            .AsNoTracking()
            .OrderBy(a => a.Name)
            .Select(a => new ArtistStat(
                a.Name,
                a.Albums.Count(),
                a.Albums.Any() ? a.Albums.Average(al => al.Price) : 0,
                a.Albums.Sum(al => al.Price)))
            .ToListAsync();
    }
}