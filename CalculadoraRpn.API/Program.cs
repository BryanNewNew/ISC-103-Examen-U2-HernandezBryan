using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Operators;
using CalculadoraRpn.API.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers();

//Conexion a la base de datos
builder.Services.AddDbContext<CalculadoraDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CalculadoraConnection")));

// Operadores registrados de forma polimórfica como IOperador
builder.Services.AddSingleton<IOperador, Suma>();
builder.Services.AddSingleton<IOperador, Resta>();
builder.Services.AddSingleton<IOperador, Multiplicacion>();
builder.Services.AddSingleton<IOperador, Division>();
builder.Services.AddSingleton<IOperador, Potencia>();

// IRpnService se registra como Scoped para mantener un estado limpio por petición HTTP
// y alinearse con el ciclo de vida de los servicios que se inyectarán después junto al DbContext.
builder.Services.AddScoped<IRpnService, RpnService>();
builder.Services.AddScoped<IOperacionService, OperacionService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();