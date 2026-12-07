using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MusicStore.Models;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;

namespace MusicStore.Pages.Albums;

public class DetailsModel : PageModel
{
    public Album Album { get; private set; } = default!;
    public List<string> Wishlist { get; private set; } = new();

    public IActionResult OnGet(int id)
    {
        var album = _context.Albums
        .Include(a => a.Artist)
        .FirstOrDefault(a => a.Id == id);
        if (album == null) return NotFound();
        Album = album;
        var wishIds = GetWishIds();
        Wishlist = _context.Albums
            .Include(a => a.Artist)
            .Where(a => wishIds.Contains(a.Id))
            .Select(a => $"{a.Title} – {a.Artist!.Name}")
            .ToList();
        return Page();
    }

    public IActionResult OnPostWish(int id)
    {
        var album = _context.Albums.Find(id);
        if (album == null) return NotFound();

        var ids = GetWishIds();
        if (ids.Contains(id))
        {
            TempData["Message"] = $"Альбом «{album.Title}» уже є у списку побажань.";
        }
        else
        {
            ids.Add(id);
            TempData["Message"] = $"Альбом «{album.Title}» додано до списку побажань.";
        }
        TempData["Wishlist"] = string.Join(",", ids);
        return RedirectToPage(new { id });
    }

    private List<int> GetWishIds()
    {
        var raw = TempData.Peek("Wishlist") as string ?? "";
        return raw.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
    }
    private readonly AppDbContext _context;

    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }
}