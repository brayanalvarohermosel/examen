using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using digimonModels.Models;

namespace digimonApi.Services
{
    public class ApiService
    {
        private readonly HttpClient client = new();

        public async Task<SavedDigimon?> GetItemAsync(string parameter)
        {
            if (string.IsNullOrWhiteSpace(parameter)) return null;

            string normalized = Uri.EscapeDataString(parameter.Trim().ToLower());
            string endpoint = $"https://digi-api.com/api/v1/digimon/{normalized}";

            HttpResponseMessage response = await client.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode) return null;

            string content = await response.Content.ReadAsStringAsync();

            try
            {
                
                var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            
                if (content.Trim().StartsWith("["))
                {
                    var list = JsonSerializer.Deserialize<List<DigimonApiModel>>(content, opts);
                    if (list == null || list.Count == 0) return null;
                    var d = list[0];
                    return new SavedDigimon
                    {
                        Name = d.Name,
                        Type = d.Type,
                        Level = d.Levels?.Count > 0 ? d.Levels[0].Level : string.Empty
                    };
                }
                else
                {
                    var d = JsonSerializer.Deserialize<DigimonApiModel>(content, opts);
                    if (d == null) return null;
                    return new SavedDigimon
                    {
                        Name = d.Name,
                        Type = d.Type,
                        Level = d.Levels?.Count > 0 ? d.Levels[0].Level : string.Empty
                    };
                }
            }
            catch
            {
                return null;
            }
        }
    }
}