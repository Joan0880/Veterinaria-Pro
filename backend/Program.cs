using backend.Data;
using backend.Repositories;
using backend.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔗 Conexión directa a SQL Server (sin config)
builder.Services.AddDbContext<VeterinariaContext>(options =>
    options.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=VeterinariaDB;Trusted_Connection=True;TrustServerCertificate=True"));

// 🔥 REGISTRO DE CAPAS
builder.Services.AddScoped<MascotaRepository>();
builder.Services.AddScoped<MascotaService>();

// 🌐 CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// 🎮 Controllers
builder.Services.AddControllers();

var app = builder.Build();

// 🔥 Activar CORS
app.UseCors("AllowAll");

// 🎯 Mapear controllers
app.MapControllers();

app.Run();