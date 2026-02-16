using System.Net.Http;
using System.Text.Json;

public class GeocodingService
{
    public static async Task<(double lat, double lon)?> GetCoordinates(string address)
    {
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("User-Agent", "HealthTrackApp");

        string url = $"https://nominatim.openstreetmap.org/search?format=json&q={address}, Tunisia";

        var response = await client.GetStringAsync(url);
        var json = JsonDocument.Parse(response);

        if (json.RootElement.GetArrayLength() == 0)
            return null;

        var item = json.RootElement[0];

        double lat = double.Parse(item.GetProperty("lat").GetString());
        double lon = double.Parse(item.GetProperty("lon").GetString());

        return (lat, lon);
    }
}
