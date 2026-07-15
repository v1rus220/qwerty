using KinologPlatform.Api.Data;
using KinologPlatform.Api.Middleware;
using KinologPlatform.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Kinolog Platform API",
        Version = "v1",
        Description = "Тестове завдання: публікація карток виводків (Litter) з урахуванням бонусних лімітів заводчика."
    });

    options.AddSecurityDefinition("X-Breeder-Id", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "X-Breeder-Id",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Імітація авторизації: Id поточного заводчика."
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=kinolog.db"));

builder.Services.AddScoped<ILitterService, LitterService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

var app = builder.Build();

// ---------- Database init (create schema + seed data for a fresh SQLite file) ----------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ---------- Middleware pipeline ----------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Глобальна обробка помилок - першою в конвеєрі, щоб перехоплювати все, що нижче.
app.UseApiExceptionHandling();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Потрібно для WebApplicationFactory у інтеграційних тестах (// TODO: додати тести).
public partial class Program { }
