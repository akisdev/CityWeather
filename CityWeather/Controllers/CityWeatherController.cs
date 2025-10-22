using CityWeather.Data;
using CityWeather.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace CityWeather.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CityWeatherController : ControllerBase
    {

        private readonly HttpClient _httpClient;
        private readonly AppConfig _config;
        private readonly AppDbContext _context;

        private readonly ILogger<CityWeatherController> _logger;

        public CityWeatherController(AppDbContext context, ILogger<CityWeatherController> logger, HttpClient httpClient, AppConfig config)
        {
            _context = context;
            _logger = logger;
            _httpClient = httpClient;
            _config = config;
        }   
        
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<CitySearchResult>>> SearchCity([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("City name is required.");

            // 1️⃣ Find matching cities in local DB
            var cities = await _context.Cities
                .Where(c => c.Name.Contains(name))
                .ToListAsync();

            if (!cities.Any())
                return NotFound("City doesn't exist in the database.");

            var results = new List<CitySearchResult>();

            foreach (var city in cities)
            {
                var searchResult = new CitySearchResult
                {
                    CityId = city.CityId,
                    Name = city.Name,
                    State = city.State,
                    Country = city.Country,
                    TouristRating = city.TouristRating,
                    DateEstablished = city.DateEstablished,
                    EstimatedPopulation = city.EstimatedPopulation
                };

                try
                {
                    // 2️⃣ Get country info from your country endpoint
                    var countryResponse = await GetCountryByNameAsync(city.Country);
                    if (countryResponse.Result is OkObjectResult okCountry && okCountry.Value is IEnumerable<CountryData> countryData)
                    {
                        var country = countryData.FirstOrDefault();
                        if (country != null)
                        {
                            searchResult.CountryCode2 = country.cca2;
                            searchResult.CountryCode3 = country.cca3;
                            searchResult.CurrencyCode = country.currencies?.Keys.FirstOrDefault();
                        }
                    }

                    // 3️⃣ Get weather info from your weather endpoint
                    var weatherResponse = await GetWeatherByCityName(city.Name);
                    if (weatherResponse.Result is OkObjectResult okWeather && okWeather.Value is WeatherData weather)
                    {
                        searchResult.Weather = weather;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Failed to fetch external data for city {City}: {Message}", city.Name, ex.Message);
                }

                results.Add(searchResult);
            }

            return Ok(results);
        }
        [HttpPost("add")]
        public async Task<ActionResult<City>> AddCity(City city)
        {
            _context.Cities.Add(city);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Added city: {Name} ({Country})", city.Name, city.Country);
            return CreatedAtAction(nameof(GetCityById), new { id = city.CityId }, city);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<City>> GetCityById(int id)
        {
            var city = await _context.Cities.FindAsync(id);
            if (city == null)
                return NotFound($"City with ID {id} not found.");
            return Ok(city);
        }
        [HttpPut("update")]
        public async Task<ActionResult> UpdateCity([FromBody] City updatedCity)
        {
            if (updatedCity.CityId == 0 || updatedCity.CityId.ToString().IsNullOrEmpty())
                return BadRequest("CityId is required to update.");

            var city = await _context.Cities.FindAsync(updatedCity.CityId);
            if (city == null)
                return NotFound($"City with ID {updatedCity.CityId} not found.");

            city.Name = updatedCity.Name;
            city.State = updatedCity.State;
            city.Country = updatedCity.Country;
            city.TouristRating = updatedCity.TouristRating;
            city.DateEstablished = updatedCity.DateEstablished;
            city.EstimatedPopulation = updatedCity.EstimatedPopulation;

            await _context.SaveChangesAsync();
            return Ok(city);
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> DeleteCity(int id)
        {
            var city = await _context.Cities.FindAsync(id);
            if (city == null)
                return NotFound($"City with ID {id} not found.");

            _context.Cities.Remove(city);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Deleted city: {Name}", city.Name);
            return Ok($"City '{city.Name}' deleted successfully.");
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<City>>> GetAllCities()
        {
            var cities = await _context.Cities.ToListAsync();
            return Ok(cities);
        }

        [HttpGet("country/{name}")]
        public async Task<ActionResult<IEnumerable<CountryData>>> GetCountryByNameAsync(string name)
        {
            var url = $"{_config.RestCountries.BaseUrl}{name}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to fetch data for {Name}: {StatusCode}", name, response.StatusCode);
                return StatusCode((int)response.StatusCode);
            }

            var country = await response.Content.ReadFromJsonAsync<IEnumerable<CountryData>>();
            return Ok(country);
        }
        [HttpGet("weather/{city}")]
        public async Task<ActionResult<WeatherData>> GetWeatherByCityName(string city)
        {
            var url = $"{_config.OpenWeather.BaseUrl}?appid={_config.OpenWeather.ApiKey}&q={city}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to fetch weather for {City}: {StatusCode}", city, response.StatusCode);
                return StatusCode((int)response.StatusCode);
            }

            var weather = await response.Content.ReadFromJsonAsync<WeatherData>();
            return Ok(weather);
        }

    }
}
