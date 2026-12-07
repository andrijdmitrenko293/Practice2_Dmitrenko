using Microsoft.EntityFrameworkCore;
using MusicStore.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.Use(async (context, next) => // власний middleware: виконується для кожного запиту
{
    var sw = System.Diagnostics.Stopwatch.StartNew(); // запускає таймер вимірювання часу обробки
    await next(context); // передає запит наступному middleware, після повернення відповідь уже сформована
    app.Logger.LogInformation("{Method} {Path} -> {Status} ({Ms} мс)", // шаблон запису журналу
        context.Request.Method, context.Request.Path, // метод (GET, POST) і шлях запиту
        context.Response.StatusCode, sw.ElapsedMilliseconds); // код стану відповіді і час обробки в мілісекундах
}); // кінець власного middleware

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) // якщо середовище не Development (наприклад, Production)
{
    app.UseExceptionHandler("/Error"); // при винятку показує сторінку /Error замість деталей помилки
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts(); // додає заголовок HSTS: браузер надалі використовує лише HTTPS
}

app.UseHttpsRedirection(); // перенаправляє запити з HTTP на HTTPS (код 307)

app.UseRouting(); // вмикає зіставлення URL із кінцевими точками

app.UseAuthorization(); // перевіряє права доступу до ресурсів (поки без автентифікації)

app.MapStaticAssets(); // підключає статичні файли з wwwroot (CSS, JS, зображення)
app.MapRazorPages() // підключає маршрути Razor Pages із папки Pages
   .WithStaticAssets(); // дозволяє сторінкам використовувати статичні ресурси з оптимізацією

app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}"); // кінцева точка без сторінки: повертає текст і поточний час

app.Run(); // запускає сервер і очікує на запити