namespace pokeapiadventure.Models;
using System.Text.Json.Serialization;

public class NamedApiResource
{
     [JsonPropertyName("name")]
     public required string Name { get; set; }
     
     [JsonPropertyName("url")]
     public required string Url { get; set; }
}
