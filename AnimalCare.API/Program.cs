using AnimalCare.API.Data;
using Microsoft.EntityFrameworkCore;
using AnimalCare.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<MascotaService>();
builder.Services.AddScoped<VeterinarioService>();
builder.Services.AddScoped<CitaService>();
builder.Services.AddScoped<UsuarioService>();

builder.Services.AddDbContext<AnimalCareContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexionSQL")
    )
);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();