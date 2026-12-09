using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Contracts.Entities;
using BCrypt.Net; // <--- ВОТ ЭТА СТРОЧКА НУЖНА

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Автоматическое создание БД и админа
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        dbContext.Database.Migrate(); // Создаем БД и таблицы

        // Проверяем, есть ли пользователь admin
        if (!dbContext.Users.Any(u => u.Name == "admin"))
        {
            // Если нет — создаем с правильным хешем для пароля 12345
            var admin = new User
            {
                Id = Guid.NewGuid(),
                Name = "admin",
                Email = "admin@mail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("12345"),
                Role = "Admin"
            };
            dbContext.Users.Add(admin);
            dbContext.SaveChanges();
            Console.WriteLine("Администратор 'admin' успешно создан (пароль: 12345).");
        }
        else
        {
            Console.WriteLine("Пользователь 'admin' уже существует в базе.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка инициализации БД: {ex.Message}");
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
