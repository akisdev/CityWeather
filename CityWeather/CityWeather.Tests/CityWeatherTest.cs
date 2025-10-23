using CityWeather.Controllers;
using CityWeather.Data;
using CityWeather.Models;
using CityWeather.Repositories;
using CityWeather.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

public class CityWeatherTest
{
    private readonly CityWeatherController _controller;
    private readonly AppDbContext _context;

    private AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "CityWeatherTestDb")
            .Options;

        var context = new AppDbContext(options);
        context.Cities.Add(new City
        {
            CityId = 13,
            Name = "Bucharest",
            State = "Bucharest",
            Country = "Romania",
            TouristRating = 5,
            DateEstablished = System.DateTime.UtcNow,
            EstimatedPopulation = 2000000
        });
        context.SaveChanges();
        return context;
    }

    public CityWeatherTest()
    {
        _context = GetInMemoryDbContext();

        var logger = Mock.Of<ILogger<CityWeatherController>>();
        var repo = new CityWeatherRepository(_context);

        var handler = new MockHttpMessageHandler(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = JsonContent.Create(new List<CountryData>
            {
                new CountryData
                {
                    cca2 = "RO",
                    cca3 = "ROU",
                    currencies = new Dictionary<string, Currency> {
                        { "RON", new Currency { name = "Romanian Leu", symbol = "lei" } }
                    }
                }
            })
        });

        var httpClient = new HttpClient(handler);

        var config = new AppConfig
        {
            RestCountries = new RestCountriesConfig { BaseUrl = "https://restcountries.com/v3.1/name/" },
            OpenWeather = new OpenWeatherConfig
            {
                BaseUrl = "https://api.openweathermap.org/data/2.5/weather",
                ApiKey = "6ddff0d93bde46bcac3ec44a5248c15b"
            }
        };

        var serviceLogger = Mock.Of<ILogger<CityWeatherService>>();
        var service = new CityWeatherService(repo, httpClient, config, serviceLogger);

        _controller = new CityWeatherController(service, logger);
    }

    [Fact]
    public async Task SearchCity_ReturnsCity_WhenCityExists()
    {
        var result = await _controller.SearchCity("Bucharest");

        var okResult = Assert.IsType<OkObjectResult>(result);
        var cities = Assert.IsAssignableFrom<List<CitySearchResult>>(okResult.Value);
        Assert.Single(cities);
        Assert.Equal("Bucharest", cities.First().Name);
        Assert.Equal("RO", cities.First().CountryCode2);
        Assert.Equal("ROU", cities.First().CountryCode3);
        Assert.Equal("RON", cities.First().CurrencyCode);
    }
}
