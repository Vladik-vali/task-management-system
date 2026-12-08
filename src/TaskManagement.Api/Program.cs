using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Подключение к базе данных PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// 2. АВТОМАТИЧЕСКОЕ СОЗДАНИЕ БАЗЫ И ПРИМЕНЕНИЕ МИГРАЦИЙ ПРИ СТАРТЕ
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        // Этот метод создаст БД (если её нет) и применит все миграции
        dbContext.Database.Migrate();
        Console.WriteLine("База данных успешно инициализирована.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка инициализации БД: {ex.Message}");
    }
}

// 3. Настройка HTTP-конвейера
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();