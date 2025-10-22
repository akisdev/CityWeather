using CityWeather.Controllers;
using CityWeather.Data;
using CityWeather.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;


public class CityWeatherControllerTests
{
    private CityWeatherController _controller;
    private AppDbContext _context;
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
    public CityWeatherControllerTests()
    {
        // In-memory DB
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "CityWeatherTestDb")
            .Options;
        _context = new AppDbContext(options);

        // Add sample data
        _context.Cities.Add(new City { CityId = 42, Name = "Targoviste", Country = "Romania", State = "Dambovita", TouristRating = 5 });
        _context.SaveChanges();

        var logger = Mock.Of<ILogger<CityWeatherController>>();
        var httpClient = new HttpClient(); // Can be mocked if needed
        var config = new AppConfig
        {
            RestCountries = new RestCountriesConfig { BaseUrl = "https://restcountries.com/v3.1/name/" },
            OpenWeather = new OpenWeatherConfig { BaseUrl = "https://api.openweathermap.org/data/2.5/weather", ApiKey = "6ddff0d93bde46bcac3ec44a5248c15b" }
        };

        _controller = new CityWeatherController(_context, logger, httpClient, config);
    }

    [Fact]
    public async Task SearchCity_ReturnsCity_WhenCityExists()
    {
        var context = GetInMemoryDbContext();
        var mockLogger = new Mock<ILogger<CityWeatherController>>();

        var handler = new MockHttpMessageHandler(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = JsonContent.Create(new List<CountryData>
            {
                new CountryData
                {
                    cca2 = "RO",
                    cca3 = "ROU",
                    currencies = new Dictionary<string, Currency> { { "RON", new Currency { name = "Romanian Leu", symbol = "lei" } } }
                }
            })
        });

        var httpClient = new HttpClient(handler);

        var config = new AppConfig
        {
            RestCountries = new RestCountriesConfig { BaseUrl = "https://restcountries.com/v3.1/name/" },
            OpenWeather = new OpenWeatherConfig { BaseUrl = "https://api.openweathermap.org/data/2.5/weather", ApiKey = "6ddff0d93bde46bcac3ec44a5248c15b" }
        };

        var controller = new CityWeatherController(context, mockLogger.Object, httpClient, config);

        var result = await controller.SearchCity("Bucharest");

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var cities = Assert.IsAssignableFrom<List<CitySearchResult>>(okResult.Value);
        Assert.Single(cities);
        Assert.Equal("Bucharest", cities.First().Name);
        Assert.Equal("RO", cities.First().CountryCode2);
        Assert.Equal("ROU", cities.First().CountryCode3);
        Assert.Equal("RON", cities.First().CurrencyCode);
    }
}