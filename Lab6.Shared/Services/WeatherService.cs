using System.Net.Http.Json;
using Lab6.Shared.Models;


namespace Lab6.Shared.Services
{
    public interface IWeatherService
    {
        Task<WeatherDisplay?> GetWeatherAsync(string city, string units = "metric");
    }

    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;

        // ⚠️  Replace with your OpenWeatherMap API key from https://openweathermap.org/api
        // For production, store this in a secrets manager or environment variable.
        private const string ApiKey = "";
        private const string BaseUrl = "https://api.openweathermap:" +
                                       ".org/data/2.5";

        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<WeatherDisplay?> GetWeatherAsync(string city, string units = "metric")
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City name cannot be empty.");

            if (ApiKey == "YOUR_API_KEY_HERE")
                throw new InvalidOperationException(
                    "Please replace YOUR_API_KEY_HERE in WeatherService.cs with your OpenWeatherMap API key.");

            var url = $"{BaseUrl}/weather?q={Uri.EscapeDataString(city)}&appid={ApiKey}&units={units}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                // Surface the API error message (e.g. "city not found")
                var error = await response.Content.ReadFromJsonAsync<WeatherResponse>();
                throw new HttpRequestException(
                    $"API returned {(int)response.StatusCode}");
            }

            var data = await response.Content.ReadFromJsonAsync<WeatherResponse>();
            if (data is null) return null;

            var unitSymbol = units == "imperial" ? "°F" : units == "metric" ? "°C" : "K";
            var windUnit = units == "imperial" ? "mph" : "m/s";

            return new WeatherDisplay
            {
                CityName    = data.Name,
                Country     = data.Sys.Country,
                WeatherMain = data.Weather[0].Main,
                Description = char.ToUpper(data.Weather[0].Description[0])
                              + data.Weather[0].Description[1..],
                IconUrl     = $"https://openweathermap.org/img/wn/{data.Weather[0].Icon}@2x.png",

                Temperature = FormatTemp(data.Main.Temp, units),
                FeelsLike   = $"Feels like {FormatTemp(data.Main.FeelsLike, units)}",
                TempMax     = FormatTemp(data.Main.TempMax, units),
                TempMin     = FormatTemp(data.Main.TempMin, units),

                Humidity    = $"{data.Main.Humidity}%",
                WindSpeed   = $"{data.Wind.Speed:F1} {windUnit}",
                Visibility  = $"{data.Visibility / 1000.0:F1} km",
                Pressure    = $"{data.Main.Pressure} hPa",
                Sunrise     = DateTimeOffset.FromUnixTimeSeconds(data.Sys.Sunrise)
                    .ToLocalTime().ToString("hh:mm tt"),
                Sunset      = DateTimeOffset.FromUnixTimeSeconds(data.Sys.Sunset)
                    .ToLocalTime().ToString("hh:mm tt"),
            };
        }
        private static string FormatTemp(double temp, string unit) =>
            unit == "metric" ? $"{temp:F1} °C" : $"{temp:F1} °F";
    }
    
}