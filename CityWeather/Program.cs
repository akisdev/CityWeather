using CityWeather.Data;
using CityWeather.Models;
using CityWeather.Repositories;
using CityWeather.Repositories.Interfaces;
using CityWeather.Services;
using CityWeather.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpClient();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

DataInitializer.InitializeDatabase();

var appConfig = builder.Configuration.GetSection("AppConfig").Get<AppConfig>();
builder.Services.AddSingleton(appConfig);
builder.Services.AddScoped<ICityWeatherRepository, CityWeatherRepository>();
builder.Services.AddScoped<ICityWeatherService, CityWeatherService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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
