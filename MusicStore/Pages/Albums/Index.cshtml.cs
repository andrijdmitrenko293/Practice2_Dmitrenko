using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Pages.Albums;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public List<Album> Albums { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Albums = await GetFilteredAlbumsAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id, string? view)
    {
        var album = await _context.Albums.FindAsync(id);
        if (album != null)
        {
            _context.Albums.Remove(album);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Альбом видалено.";
        }
        else
        {
            TempData["Message"] = "Альбом не знайдено.";
        }
        return RedirectToPage(new { view, Search });
    }

    public async Task<IActionResult> OnGetExportAsync()
    {
        var albums = await GetFilteredAlbumsAsync();
        var sb = new StringBuilder();
        sb.AppendLine("Id;Назва;Виконавець;Рік;Жанр;Ціна");
        foreach (var a in albums)
        {
            sb.AppendLine(string.Join(";",
                a.Id, Csv(a.Title), Csv(a.Artist?.Name ?? ""), a.Year, Csv(a.Genre),
                a.Price.ToString("0.00", CultureInfo.InvariantCulture)));
        }

        // UTF-8 з BOM, щоб Excel правильно відкрив кирилицю
        var bytes = new UTF8Encoding(true).GetPreamble()
            .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
            .ToArray();
        return File(bytes, "text/csv; charset=utf-8", "albums.csv");
    }

    private async Task<List<Album>> GetFilteredAlbumsAsync()
    {
        var query = _context.Albums
            .Include(a => a.Artist)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            query = query.Where(a => a.Title.Contains(Search));
        }

        return await query.ToListAsync();
    }

    private static string Csv(string s) =>
        s.Contains(';') || s.Contains('"') ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
}