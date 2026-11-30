using Backend.dapper;
using Backend.Repository.BloqueoHorarios;
using Backend.Repository.Citas;
using Backend.Repository.HorariosBase;
using Backend.Repository.Pacientes;
using Backend.Repository.Psicologas;
using Backend.services.BloqueosAgenda;
using Backend.services.Citas;
using Backend.services.GoogleCalendar;
using Backend.services.HorariosBase;
using Backend.services.Pacientes;
using Backend.services.Psicologas;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;
using System.Threading.RateLimiting;

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Implementaion de Dapper
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<IDapperService, DapperService>();

//Repositorios y Servicios de los Endpoints
builder.Services.AddScoped<IPacientesRepository,PacientesRepository>();
builder.Services.AddScoped<IPacientesService,PacientesService>();
builder.Services.AddScoped<IPsicologasRepository,PsicologasRepository>();
builder.Services.AddScoped<IPsicologasService,PsicologasService>();
builder.Services.AddScoped<IHorariosBaseRepository,HorariosBaseRepository>();
builder.Services.AddScoped<IHorariosBaseService,HorariosBaseService>();
builder.Services.AddScoped<IBloqueosAgendaRepository,BloqueosAgendaRepository>();
builder.Services.AddScoped<IBloqueosAgendaService,BloqueosAgendaService>();
builder.Services.AddScoped<ICitasRepository,CitasRepository>();
builder.Services.AddScoped<ICitasService,CitasService>();

//Implementacion de Google Calendar
builder.Services.AddScoped<IGoogleCalendarService,GoogleCalendarService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();


//Rate Limiter
builder.Services.AddRateLimiter(options =>
{

    //Politica de Prueba
     options.AddFixedWindowLimiter(
        "TestPolicy",
        config =>
        {
            config.PermitLimit = 3;
            config.Window = TimeSpan.FromMinutes(1);
            config.QueueLimit = 0;
        });

    // Lectura (GET)
    options.AddFixedWindowLimiter(
        "ReadPolicy",
        config =>
        {
            config.PermitLimit = 20;
            config.Window = TimeSpan.FromMinutes(1);

            config.QueueLimit = 0;

            config.QueueProcessingOrder =
                QueueProcessingOrder.OldestFirst;
        });

    // Escritura (POST, PUT, PATCH, DELETE)
    options.AddFixedWindowLimiter(
        "WritePolicy",
        config =>
        {
            config.PermitLimit = 10;
            config.Window = TimeSpan.FromMinutes(1);

            config.QueueLimit = 0;

            config.QueueProcessingOrder =
                QueueProcessingOrder.OldestFirst;
        });

    //Mensaje de Error cuando se reciben muchas peticiones
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = 429;

        context.HttpContext.Response.ContentType =
            "application/json";

        var response = new
        {
            Success = false,
            Message = "Se ha excedido el límite de solicitudes permitidas. Intente nuevamente en unos momentos."
        };

        await context.HttpContext.Response.WriteAsync(
            JsonSerializer.Serialize(response),
            token);
    };
});

//Implementacion de los CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.MapOpenApi();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
       options.SwaggerEndpoint("/openapi/v1.json","CitasPsicologaApi"); 
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.Run();