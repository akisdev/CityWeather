using CityWeather.Models;
using CityWeather.Services.Interfaces;
using CityWeather.Repositories.Interfaces;

namespace CityWeather.Services
{
    public class CityWeatherService : ICityWeatherService
    {
        private readonly ICityWeatherRepository _repository;
        private readonly HttpClient _httpClient;
        private readonly AppConfig _config;
        private readonly ILogger<CityWeatherService> _logger;

        public CityWeatherService(ICityWeatherRepository repository, HttpClient httpClient, AppConfig config, ILogger<CityWeatherService> logger)
        {
            _repository = repository;
            _httpClient = httpClient;
            _config = config;
            _logger = logger;
        }

        public async Task<IEnumerable<CitySearchResult>> SearchCityAsync(string name)
        {
            var cities = await _repository.SearchByNameAsync(name);
            var results = new List<CitySearchResult>();

            foreach (var city in cities)
            {
                var result = new CitySearchResult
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
                    var country = (await GetCountryAsync(city.Country))?.FirstOrDefault();
                    if (country != null)
                    {
                        result.CountryCode2 = country.cca2;
                        result.CountryCode3 = country.cca3;
                        result.CurrencyCode = country.currencies?.Keys.FirstOrDefault();
                    }

                    result.Weather = await GetWeatherAsync(city.Name);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Failed external data for {City}: {Message}", city.Name, ex.Message);
                }

                results.Add(result);
            }

            return results;
        }

        public async Task<City?> AddCityAsync(City city)
        {
            await _repository.AddAsync(city);
            await _repository.SaveChangesAsync();
            return city;
        }
        public async Task<City?> GetCityByIdAsync(int id)
        {
            var city = await _repository.GetByIdAsync(id);
            return city;
        }

        public async Task<City?> UpdateCityAsync(City updatedCity)
        {
            var city = await _repository.GetByIdAsync(updatedCity.CityId);
            if (city == null) return null;

            city.Name = updatedCity.Name;
            city.State = updatedCity.State;
            city.Country = updatedCity.Country;
            city.TouristRating = updatedCity.TouristRating;
            city.DateEstablished = updatedCity.DateEstablished;
            city.EstimatedPopulation = updatedCity.EstimatedPopulation;

            await _repository.UpdateAsync(city);
            return city;
        }

        public async Task<bool> DeleteCityAsync(int id)
        {
            var city = await _repository.GetByIdAsync(id);
            if (city == null) return false;

            await _repository.DeleteAsync(city);
            return true;
        }

        public async Task<IEnumerable<City>> GetAllCitiesAsync() => await _repository.GetAllAsync();

        public async Task<WeatherData?> GetWeatherAsync(string city)
        {
            var url = $"{_config.OpenWeather.BaseUrl}?appid={_config.OpenWeather.ApiKey}&q={city}";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<WeatherData>();
        }

        public async Task<IEnumerable<CountryData>?> GetCountryAsync(string country)
        {
            var url = $"{_config.RestCountries.BaseUrl}{country}";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<IEnumerable<CountryData>>();
        }
    }
}
