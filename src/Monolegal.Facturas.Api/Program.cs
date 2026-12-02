using System.Text.Json.Serialization;
using MongoDB.Driver;
using Monolegal.Facturas.Application;
using Monolegal.Facturas.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Configuración de MongoDB
MapeoMongo.Registrar();
var mongo = builder.Configuration.GetSection("Mongo");
builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(mongo["ConnectionString"]));
builder.Services.AddSingleton(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(mongo["DatabaseName"]));

// Configuración del correo
var smtp = builder.Configuration.GetSection("Smtp").Get<SmtpSettings>() ?? new SmtpSettings();
builder.Services.AddSingleton(smtp);

// Inyección de dependencias: interfaz -> implementación
builder.Services.AddScoped<IFacturaRepository, MongoFacturaRepository>();
builder.Services.AddScoped<IClienteRepository, MongoClienteRepository>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<ProcesadorRecordatorios>();
builder.Services.AddScoped<ConsultaFacturas>();
builder.Services.AddSingleton<Monolegal.Facturas.Api.EjecutorRecordatorios>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();

// Permite que el frontend (Angular, puerto 4200) llame a la API
builder.Services.AddCors(o => o.AddPolicy("Frontend",
    p => p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.MapControllers();

app.Run();