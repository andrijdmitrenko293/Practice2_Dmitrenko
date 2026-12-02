using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MusicStore.Pages.Artists;

public class InfoModel : PageModel
{
    public string? Artist { get; private set; }

    public void OnGet(string? artist)
    {
        Artist = artist;
    }
}