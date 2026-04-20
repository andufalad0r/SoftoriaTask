using Microsoft.EntityFrameworkCore;
using SoftoriaTask.Application.Services;
using SoftoriaTask.Application.Services.Contracts;
using SoftoriaTask.Infrastructure;
using SoftoriaTask.Infrastructure.BackgroundServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddTransient<IScraperService, CoinMarketScrapeService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddHostedService<CoinMarketScraperBackgroundService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tokens.db",
        b => b.MigrationsAssembly("SoftoriaTask.Infrastructure")));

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
