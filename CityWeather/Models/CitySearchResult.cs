namespace CityWeather.Models
{
    public class CitySearchResult
    {
        public int CityId { get; set; }
        public string Name { get; set; }
        public string State { get; set; }         // Geographic sub-region
        public string Country { get; set; }
        public int TouristRating { get; set; }    // 1-5
        public DateTime DateEstablished { get; set; }
        public long EstimatedPopulation { get; set; }

        // Additional info from REST Countries API
        public string CountryCode2 { get; set; }  // Alpha-2
        public string CountryCode3 { get; set; }  // Alpha-3
        public string CurrencyCode { get; set; }

        // Weather info from OpenWeather API
        public WeatherData? Weather { get; set; }
    }
}
