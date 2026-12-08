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
    public class IndexModel : PageModel
    {
        private readonly MusicStore.Data.AppDbContext _context;

        public IndexModel(MusicStore.Data.AppDbContext context)
        {
            _context = context;
        }

        public IList<Artist> Artists { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Artists = await _context.Artists
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
