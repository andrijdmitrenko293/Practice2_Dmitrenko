using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicStore.Data;
using MusicStore.Models;

namespace MusicStore.Pages_Albums
{
    // Клас моделі сторінки успадковується від базового класу PageModel
    public class CreateModel : PageModel
    {
        // Поле для зберігання посилання на контекст бази даних Entity Framework Core
        private readonly AppDbContext _context;

        // Конструктор: отримуємо AppDbContext через впровадження залежностей (Dependency Injection)
        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        // Обробник HTTP GET-запиту (спрацьовує, коли користувач просто відкриває сторінку /Albums/Create)
        public IActionResult OnGet()
        {
            // Завантажуємо список виконавців із БД для випадаючого списку <select>
            ViewData["ArtistId"] = new SelectList(_context.Artists, "Id", "Name");

            // Повертаємо HTML-розмітку поточної сторінки (Create.cshtml)
            return Page();
        }

        [BindProperty]
        public Album Album { get; set; } = default!;

        // Асинхронний обробник HTTP POST-запиту (спрацьовує при натисканні кнопки «Створити»)
        public async Task<IActionResult> OnPostAsync()
        {
            // Серверна валідація: перевіряємо, чи відповідають введені дані атрибутам моделі ([Required], [Range], [YearRange])
            if (!ModelState.IsValid)
            {
                // Повторно завантажуємо список виконавців, бо ViewData очищається між запитами
                ViewData["ArtistId"] = new SelectList(_context.Artists, "Id", "Name");

                // Повертаємо користувача на ту саму форму зі збереженням введених даних та показом помилок
                return Page();
            }

            // Додаємо новий об'єкт альбому до відстеження змін у EF Core
            _context.Albums.Add(Album);

            // Асинхронно зберігаємо зміни в базі даних SQL Server
            await _context.SaveChangesAsync();

            // Записуємо одноразове повідомлення про успіх у TempData
            TempData["Message"] = $"Альбом «{Album.Title}» додано.";

            // Перенаправляємо на сторінку списку альбомів за шаблоном Post-Redirect-Get (PRG)
            return RedirectToPage("./Index");
        }
    }
}