using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Pages_Artists
{
    public class DetailsModel : PageModel
    {
        private readonly MusicStore.Data.AppDbContext _context;

        public DetailsModel(MusicStore.Data.AppDbContext context)
        {
            _context = context;
        }

        public Artist Artist { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var artist = await _context.Artists
            .Include(a => a.Albums)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

            if (artist is not null)
            {
                Artist = artist;

                return Page();
            }

            return NotFound();
        }
    }
}
