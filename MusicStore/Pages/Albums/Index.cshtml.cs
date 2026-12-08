using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Pages_Albums
{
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

        public async Task<IActionResult> OnGetExportAsync()
        {
            var albums = await GetFilteredAlbumsAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Назва альбому;Виконавець;Рік випуску;Кількість треків;Жанр;Ціна, грн");

            foreach (var a in albums)
            {
                var artistName = a.Artist?.Name ?? "";
                var price = a.Price.ToString("F2", CultureInfo.InvariantCulture);
                sb.AppendLine($"{a.Title};{artistName};{a.Year};{a.TrackCount};{a.Genre};{price}");
            }

            var preamble = Encoding.UTF8.GetPreamble();
            var body = Encoding.UTF8.GetBytes(sb.ToString());
            var bytes = preamble.Concat(body).ToArray();

            return File(bytes, "text/csv; charset=utf-8", "albums.csv");
        }

        private async Task<List<Album>> GetFilteredAlbumsAsync()
        {
            var query = _context.Albums
                .Include(a => a.Artist)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Search))
            {
                var term = Search.Trim();
                query = query.Where(a =>
                    a.Title.Contains(term) ||
                    (a.Artist != null && a.Artist.Name.Contains(term)) ||
                    a.Genre.Contains(term));
            }

            return await query.ToListAsync();
        }
    }
}