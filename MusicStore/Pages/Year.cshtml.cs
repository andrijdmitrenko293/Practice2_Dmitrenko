using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using MusicStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace MusicStore.Pages;

public class YearModel : PageModel
{
    private readonly AppDbContext _context;

    public YearModel(AppDbContext context)
    {
        _context = context;
    }

    public int? Year { get; private set; }
    public List<int> AvailableYears { get; private set; } = new();
    public List<Album> Albums { get; private set; } = new();

    public async Task OnGetAsync(int? year)
    {
        Year = year;

        AvailableYears = await _context.Albums
            .Select(a => a.Year)
            .Distinct()
            .OrderByDescending(y => y)
            .ToListAsync();

        var query = _context.Albums
            .Include(a => a.Artist)
            .AsNoTracking();

        if (year.HasValue)
        {
            query = query.Where(a => a.Year == year.Value);
        }

        Albums = await query
            .OrderBy(a => a.Title)
            .ToListAsync();
    }
}