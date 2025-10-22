namespace CityWeather.Models
{
    public class AppConfig
    {
        public RestCountriesConfig RestCountries { get; set; }
        public OpenWeatherConfig OpenWeather { get; set; }
    }

    public class RestCountriesConfig
    {
        public string BaseUrl { get; set; }
    }

    public class OpenWeatherConfig
    {
        public string BaseUrl { get; set; }
        public string ApiKey { get; set; }
    }
}
