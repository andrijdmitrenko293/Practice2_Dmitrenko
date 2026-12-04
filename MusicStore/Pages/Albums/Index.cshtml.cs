using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MusicStore.Models;

namespace MusicStore.Pages.Albums;

public class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public List<Album> Albums { get; private set; } = new();

    public void OnGet()
    {
        Albums = Filter();
    }

    public IActionResult OnPostDelete(int id, string? view)
    {
        TempData["Message"] = AlbumStore.Remove(id) ? "Альбом видалено." : "Альбом не знайдено.";
        return RedirectToPage(new { view, Search });
    }

    public IActionResult OnGetExport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id;Назва;Виконавець;Рік;Жанр;Ціна");
        foreach (var a in Filter())
        {
            sb.AppendLine(string.Join(";",
                a.Id, Csv(a.Title), Csv(a.ArtistName), a.Year, Csv(a.Genre),
                a.Price.ToString("0.00", CultureInfo.InvariantCulture)));
        }

        // UTF-8 з BOM, щоб Excel правильно відкрив кирилицю
        var bytes = new UTF8Encoding(true).GetPreamble()
            .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
            .ToArray();
        return File(bytes, "text/csv; charset=utf-8", "albums.csv");
    }

    private List<Album> Filter()
    {
        var list = AlbumStore.GetAll();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            list = list.Where(a => a.Title.Contains(Search, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        return list;
    }

    private static string Csv(string s) =>
        s.Contains(';') || s.Contains('"') ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
}