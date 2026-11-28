using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Operators;
using CalculadoraRpn.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers()
//Forma mas facil de devolver codigo 400
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errores = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Datos de entrada inválidos." : e.ErrorMessage)
                .ToList();

            var response = new ResponseDto<object>
            {
                Status = false,
                Message = string.Join(" | ", errores),
                Data = null,
                StatusCode = StatusCodes.Status400BadRequest
            };

            return new BadRequestObjectResult(response);
        };
    });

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