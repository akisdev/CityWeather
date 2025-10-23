using CityWeather.Data;
using CityWeather.Models;
using CityWeather.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CityWeather.Repositories
{
    public class CityWeatherRepository : ICityWeatherRepository
    {
        private readonly AppDbContext _context;

        public CityWeatherRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<City>> GetAllAsync() => await _context.Cities.ToListAsync();

        public async Task<City?> GetByIdAsync(int id) => await _context.Cities.FindAsync(id);

        public async Task<IEnumerable<City>> SearchByNameAsync(string name) =>
            await _context.Cities.Where(c => c.Name.Contains(name)).ToListAsync();

        public async Task AddAsync(City city)
        {
            await _context.Cities.AddAsync(city);
        }

        public async Task UpdateAsync(City city)
        {
            _context.Cities.Update(city);
            await SaveChangesAsync();
        }

        public async Task DeleteAsync(City city)
        {
            _context.Cities.Remove(city);
            await SaveChangesAsync();
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
