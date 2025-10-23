using CityWeather.Data;
using CityWeather.Models;
using CityWeather.Services.Interfaces;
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
        private readonly ICityWeatherService _service;
        private readonly ILogger<CityWeatherController> _logger;

        public CityWeatherController(ICityWeatherService service, ILogger<CityWeatherController> logger)
        {
            _service = service;
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchCity([FromQuery] string name)
        {
            var results = await _service.SearchCityAsync(name);
            if (!results.Any())
                return NotFound($"No cities found matching '{name}'.");
            return Ok(results);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddCity([FromBody] City city)
        {
            var added = await _service.AddCityAsync(city);
            return CreatedAtAction(nameof(SearchCity), new { name = added.Name }, added);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateCity([FromBody] City updatedCity)
        {
            var result = await _service.UpdateCityAsync(updatedCity);
            if (result == null)
                return NotFound($"City with ID {updatedCity.CityId} not found.");
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteCity(int id)
        {
            var deleted = await _service.DeleteCityAsync(id);
            if (!deleted)
                return NotFound($"City with ID {id} not found.");
            return NoContent();
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllCities()
        {
            var cities = await _service.GetAllCitiesAsync();
            return Ok(cities);
        }
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetCityById(int id)
        {
            var city = await _service.GetCityByIdAsync(id);
            if (city == null)
                return NotFound($"City with ID {id} not found.");

            return Ok(city);
        }
    }
}
