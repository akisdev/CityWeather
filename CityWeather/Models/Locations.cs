namespace CityWeather.Models
{
    public class Locations
    {
        public int id { get; set; }
        public string? name { get; set; }
        public string? state { get; set; }
        public string? country { get; set; }
        public Coords? coord { get; set; }
        public class Coords
        {
            public double? lon { get; set; }
            public double? lat { get; set; }
        }

    }
}
