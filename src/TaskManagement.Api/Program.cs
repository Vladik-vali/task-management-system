using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Подключение к базе данных PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Добавление контроллеров и OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// 3. Настройка HTTP-конвейера
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
