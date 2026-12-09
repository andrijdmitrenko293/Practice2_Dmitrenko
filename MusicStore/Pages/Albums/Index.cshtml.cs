using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        [BindProperty(SupportsGet = true)]
        public int? ArtistId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? YearFrom { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? YearTo { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageSize { get; set; } = 5;

        public string? CurrentSort { get; set; }
        public string TitleSort { get; set; } = "";
        public string YearSort { get; set; } = "";

        public SelectList ArtistOptions { get; set; } = default!;
        public PaginatedList<Album> Albums { get; set; } = default!;

        public async Task OnGetAsync(string? sortOrder, int? pageIndex)
        {
            CurrentSort = sortOrder;
            TitleSort = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            YearSort = sortOrder == "year" ? "year_desc" : "year";

            if (PageSize is not (5 or 10 or 20))
            {
                PageSize = 5;
            }

            ArtistOptions = new SelectList(
                await _context.Artists.OrderBy(a => a.Name).AsNoTracking().ToListAsync(),
                "Id",
                "Name",
                ArtistId);

            var query = BuildFilteredQuery();

            query = sortOrder switch
            {
                "title_desc" => query.OrderByDescending(a => a.Title),
                "year" => query.OrderBy(a => a.Year).ThenBy(a => a.Title),
                "year_desc" => query.OrderByDescending(a => a.Year).ThenBy(a => a.Title),
                _ => query.OrderBy(a => a.Title)
            };

            int currentPage = pageIndex ?? 1;

            var sql = query
                .Skip((currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToQueryString();

            Console.WriteLine("=== SQL-ЗАПИТ ДЛЯ ЗВІТУ ===");
            Console.WriteLine(sql);

            Albums = await PaginatedList<Album>.CreateAsync(query, currentPage, PageSize);
        }

        public async Task<IActionResult> OnGetExportAsync()
        {
            var albums = await BuildFilteredQuery()
                .OrderBy(a => a.Title)
                .ToListAsync();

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

        private IQueryable<Album> BuildFilteredQuery()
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

            if (ArtistId.HasValue)
            {
                query = query.Where(a => a.ArtistId == ArtistId.Value);
            }

            if (YearFrom.HasValue)
            {
                query = query.Where(a => a.Year >= YearFrom.Value);
            }

            if (YearTo.HasValue)
            {
                query = query.Where(a => a.Year <= YearTo.Value);
            }

            return query;
        }
    }
}