using CityWeather.Models;

namespace CityWeather.Repositories.Interfaces
{
    public interface ICityWeatherRepository
    {
        Task<IEnumerable<City>> GetAllAsync();
        Task<City?> GetByIdAsync(int id);
        Task<IEnumerable<City>> SearchByNameAsync(string name);
        Task AddAsync(City city);
        Task UpdateAsync(City city);
        Task DeleteAsync(City city);
        Task SaveChangesAsync();
    }
}
