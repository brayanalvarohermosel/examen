using System.Text.Json.Serialization;

namespace digimonModels.Models
{
    
    public class DigimonApiModel
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("type")]
        public string Type { get; set; } = "";

        [JsonPropertyName("levels")]
        public List<LevelModel> Levels { get; set; } = new();
    }

    public class LevelModel
    {
        [JsonPropertyName("level")]
        public string Level { get; set; } = "";
    }

    
    public class SavedDigimon
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("level")]
        public string Level { get; set; } = "";

        [JsonPropertyName("type")]
        public string Type { get; set; } = "";
    }
}