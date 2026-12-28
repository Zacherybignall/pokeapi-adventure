namespace pokeapiadventure.Models;
using System.Text.Json.Serialization;

public class Pokemon
{
    [JsonPropertyName("Name")]
    public required string Name { get; set; }
    
    [JsonPropertyName("Height")]
    public required int Height { get; set; }
    
    [JsonPropertyName("Types")]
    public required TypesOfPokemon[] Types { get; set; }
}