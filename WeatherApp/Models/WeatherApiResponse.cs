namespace WeatherApp.Models
{
    public class WeatherApiResponse
    {
        public MainData Main { get; set; }
        public Weather[] Weather { get; set; }
        public WindData Wind { get; set; }
        public string Name { get; set; }
        public int Cod { get; set; }
    }

    public class MainData
    {
        public float Temp { get; set; }
        public float Feels_like { get; set; }
        public float Humidity { get; set; }
    }

    public class Weather
    {
        public string Description { get; set; }
    }

    public class WindData
    {
        public float Speed { get; set; }
    }
}