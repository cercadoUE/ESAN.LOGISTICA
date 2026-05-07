using ESAN.LOGISTICA.API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Obtener la cadena de conexión desde appsettings.json
// Asegúrate de que en appsettings.json se llame "DevConnection"
var connectionString = builder.Configuration.GetConnectionString("DevConnection");

// 2. Registrar el DbContext en el contenedor de servicios
builder.Services.AddDbContext<LogisticaDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configurar el pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();

app.Run();