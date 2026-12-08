using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Pages_Artists
{
    public class CreateModel : PageModel
    {
        private readonly MusicStore.Data.AppDbContext _context;

        public CreateModel(MusicStore.Data.AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Artist Artist { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Artists.Add(Artist);
            await _context.SaveChangesAsync();
            TempData["Message"] = $"Виконавця «{Artist.Name}» додано.";

            return RedirectToPage("./Index");
        }
    }
}
