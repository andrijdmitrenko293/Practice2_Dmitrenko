using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MusicStore.Models;

namespace MusicStore.Pages.Albums;

public class DetailsModel : PageModel
{
    public Album Album { get; private set; } = default!;
    public List<string> Wishlist { get; private set; } = new();

    public IActionResult OnGet(int id)
    {
        var album = AlbumStore.Find(id);
        if (album == null) return NotFound();
        Album = album;
        Wishlist = GetWishIds()
            .Select(AlbumStore.Find)
            .Where(a => a != null)
            .Select(a => $"{a!.Title} – {a.ArtistName}")
            .ToList();
        return Page();
    }

    public IActionResult OnPostWish(int id)
    {
        var album = AlbumStore.Find(id);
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
}