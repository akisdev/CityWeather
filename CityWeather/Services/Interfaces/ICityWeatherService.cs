using CityWeather.Models;

namespace CityWeather.Services.Interfaces
{
    public interface ICityWeatherService
    {
        Task<IEnumerable<CitySearchResult>> SearchCityAsync(string name);
        Task<City?> AddCityAsync(City city);
        Task<City?> UpdateCityAsync(City updatedCity);
        Task<bool> DeleteCityAsync(int id);
        Task<City?> GetCityByIdAsync(int id);
        Task<IEnumerable<City>> GetAllCitiesAsync();
        Task<WeatherData?> GetWeatherAsync(string city);
        Task<IEnumerable<CountryData>?> GetCountryAsync(string country);
    }
}
