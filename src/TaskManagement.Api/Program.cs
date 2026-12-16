using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Contracts.Entities;
using BCrypt.Net;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TaskManagement.Api.Services;
using TaskManagement.Contracts;
using TaskManagement.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers(); 
builder.Services.AddOpenApi();
builder.Services.AddScoped<ITaskCrudService, TaskCrudService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IUserCrudService, UserCrudService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

var jwtKey = "SUPER_SECRET_KEY_FOR_TASK_MANAGEMENT_SYSTEM_1234567890"; // Секретный ключ
var jwtIssuer = "TaskManagementApi";
var jwtAudience = "TaskManagementClient";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        dbContext.Database.Migrate();

        var adminPassword = builder.Configuration["ADMIN_PASSWORD"];

        if (!string.IsNullOrEmpty(adminPassword) && !dbContext.Users.Any(u => u.Name == "admin"))
        {
            var admin = new User
            {
                Id = Guid.NewGuid(),
                Name = "admin",
                Email = "admin@mail.com",
                Password = BCrypt.Net.BCrypt.HashPassword(adminPassword),
                Role = "Admin"
            };
            dbContext.Users.Add(admin);
            dbContext.SaveChanges();
            Console.WriteLine("Администратор 'admin' успешно создан (пароль взят из конфигурации).");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка инициализации БД: {ex.Message}");
        throw;
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = "Внутренняя ошибка сервера" });
    });
});

app.UseStatusCodePages(async context =>
{
    if (context.HttpContext.Response.StatusCode == 404)
    {
        context.HttpContext.Response.ContentType = "application/problem+json";
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
            title = "Ресурс не найден",
            status = 404
        });
    }
});

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseAuthentication(); // Проверка токена
app.UseAuthorization();  // Проверка прав
app.MapControllers();

app.Run();
