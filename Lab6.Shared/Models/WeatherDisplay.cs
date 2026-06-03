namespace Lab6.Shared.Models;

public class WeatherDisplay
{
    // City info
    public string CityName    { get; set; } = string.Empty;
    public string Country     { get; set; } = string.Empty;

    // Condition
    public string WeatherMain { get; set; } = string.Empty;  // "Clear", "Rain", etc. — used for background gradient
    public string Description { get; set; } = string.Empty;  // "light rain", "clear sky"
    public string IconUrl     { get; set; } = string.Empty;  // OpenWeather icon URL

    // Temperature (pre-formatted strings e.g. "22.4 °C")
    public string Temperature { get; set; } = string.Empty;
    public string FeelsLike   { get; set; } = string.Empty;
    public string TempMax     { get; set; } = string.Empty;
    public string TempMin     { get; set; } = string.Empty;

    // Detail cards
    public string Humidity    { get; set; } = string.Empty;  // "72%"
    public string WindSpeed   { get; set; } = string.Empty;  // "5.2 m/s"
    public string Visibility  { get; set; } = string.Empty;  // "10 km"
    public string Pressure    { get; set; } = string.Empty;  // "1013 hPa"
    public string Sunrise     { get; set; } = string.Empty;  // "06:12 AM"
    public string Sunset      { get; set; } = string.Empty;  // "07:45 PM"
}