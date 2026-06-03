// Lab6.Shared/Models/OpenWeatherResponse.cs
using System.Text.Json.Serialization;

namespace Lab6.Shared.Models;

public class WeatherResponse
{
    [JsonPropertyName("name")]    public string Name { get; set; } = "";
    [JsonPropertyName("weather")] public WeatherCondition[] Weather { get; set; } = [];
    [JsonPropertyName("main")]    public MainData Main { get; set; } = new();
    [JsonPropertyName("wind")]    public WindData Wind { get; set; } = new();
    [JsonPropertyName("sys")]     public SysData Sys { get; set; } = new();
    [JsonPropertyName("visibility")] public int Visibility { get; set; }
}

public class WeatherCondition
{
    [JsonPropertyName("main")]        public string Main { get; set; } = "";
    [JsonPropertyName("description")] public string Description { get; set; } = "";
    [JsonPropertyName("icon")]        public string Icon { get; set; } = "";
}

public class MainData
{
    [JsonPropertyName("temp")]       public double Temp { get; set; }
    [JsonPropertyName("feels_like")] public double FeelsLike { get; set; }
    [JsonPropertyName("temp_min")]   public double TempMin { get; set; }
    [JsonPropertyName("temp_max")]   public double TempMax { get; set; }
    [JsonPropertyName("humidity")]   public int Humidity { get; set; }
    [JsonPropertyName("pressure")]   public int Pressure { get; set; }
}

public class WindData
{
    [JsonPropertyName("speed")] public double Speed { get; set; }
}

public class SysData
{
    [JsonPropertyName("country")] public string Country { get; set; } = "";
    [JsonPropertyName("sunrise")] public long Sunrise { get; set; }
    [JsonPropertyName("sunset")]  public long Sunset { get; set; }
}