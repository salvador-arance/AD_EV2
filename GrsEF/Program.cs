using GrsEF.Data;
using GrsEF.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddDbContext<BdGrsContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("BDGrsConnection")));
builder.Services.AddControllers();
builder.Services.AddScoped<GrsRepository>();
builder.Services.AddScoped<EtapasRepository>();
builder.Services.AddScoped<ClientesOcupacionesRepository>();
builder.Services.AddScoped<AlberguesRepository>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
