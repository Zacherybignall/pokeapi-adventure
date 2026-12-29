namespace pokeapiadventure.Models;
using System.Text.Json.Serialization;

public class Pokemon
{
    [JsonPropertyName("name")]
    public required string Name { get; set; }
    
    [JsonPropertyName("height")]
    public required int Height { get; set; }
    
    [JsonPropertyName("types")]
    public required TypesOfPokemon[] Types { get; set; }
}