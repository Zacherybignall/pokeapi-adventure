namespace pokeapiadventure.Models;
using System.Text.Json.Serialization;

public class NamedApiResource
{
     [JsonPropertyName("Name")]
     public required string Name { get; set; }
     
     [JsonPropertyName("Url")]
     public required string Url { get; set; }
}
