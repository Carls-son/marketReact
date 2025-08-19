using System.Net.Http;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Server.Models;

namespace Server.Services
{
    public class MarketstockService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public MarketstockService(HttpClient httpClient, IOptions<MarketstockOptions> options)
        {
            _httpClient = httpClient;
            _apiKey = options.Value.ApiKey;
        }

        public async Task<MarketstockResponse?> GetEndOfDayDataAsync(string symbols)
        {
            var url = $"https://api.marketstack.com/v1/eod?access_key={_apiKey}&symbols={symbols}";
            using var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var rawJson = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Marketstack raw response: {rawJson}");
            var result = JsonSerializer.Deserialize<MarketstockResponse>(rawJson);
            Console.WriteLine($"Deserialized result: {result}");
            return result;
        }
    }

    // Example response model (simplified)
    public class MarketstockResponse
    {
        [System.Text.Json.Serialization.JsonPropertyName("pagination")]
        public Pagination? Pagination { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("data")]
        public List<StockData>? Data { get; set; }
    }

    public class Pagination
    {
        [System.Text.Json.Serialization.JsonPropertyName("limit")]
        public int Limit { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("offset")]
        public int Offset { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("count")]
        public int Count { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("total")]
        public int Total { get; set; }
    }

    public class StockData
    {
        [System.Text.Json.Serialization.JsonPropertyName("symbol")]
        public string? Symbol { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("open")]
        public decimal? Open { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("close")]
        public decimal? Close { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("date")]
        public string? Date { get; set; }
    }
}