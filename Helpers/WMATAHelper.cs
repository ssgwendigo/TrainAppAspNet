using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace TrainAppAspNet.Helpers
{
    public class WMATAHelper
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private const string BaseUrl = "https://api.wmata.com";

        public WMATAHelper(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["WMATA:PrimaryApiKey"] ?? throw new Exception("API key not configured");
            _httpClient.DefaultRequestHeaders.Add("api_key", _apiKey);
        }

        public async Task<IActionResult> ValidateApiKey()
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/Misc/Validate");
            return new OkObjectResult(new { valid = response.IsSuccessStatusCode });
        }

        public async Task<IActionResult> GetStationList(string? line)
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/Rail.svc/json/jStations");
            
            if (!response.IsSuccessStatusCode)
                return new StatusCodeResult((int)response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var stations = JsonSerializer.Deserialize<WMATAStationResponse>(content)?.Stations;

            if (!string.IsNullOrEmpty(line))
            {
                stations = stations?
                    .Where(s => s.LineCodes.Contains(line.ToUpper()))
                    .ToList();
            }

            return new OkObjectResult(stations);
        }

        public async Task<IActionResult> GetStationTimes(string stationCode)
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/StationPrediction.svc/json/GetPrediction/{stationCode}");
            
            if (!response.IsSuccessStatusCode)
                return new StatusCodeResult((int)response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var predictions = JsonSerializer.Deserialize<WMATAPredictionResponse>(content);
            
            return new OkObjectResult(predictions?.Trains);
        }

        public async Task<IActionResult> GetNextTrains(string stationCode)
        {
            return await GetStationTimes(stationCode);
        }

        // Response classes
        private class WMATAStationResponse
        {
            public List<Station> Stations { get; set; } = new();
            
            public class Station
            {
                public string? Code { get; set; }
                public string? Name { get; set; }
                public List<string> LineCodes { get; set; } = new();
            }
        }

        private class WMATAPredictionResponse
        {
            public List<Train> Trains { get; set; } = new();
            
            public class Train
            {
                public string? Line { get; set; }
                public string? Destination { get; set; }
                public int Min { get; set; }
            }
        }
    }
}