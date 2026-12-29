namespace pokeapiadventure.Models;
using System.Text.Json.Serialization;

public class TypesOfPokemon
{
     [JsonPropertyName("slot")]
     public required int Slot { get; set; }
     
     [JsonPropertyName("type")]
     public required NamedApiResource Type { get; set; }
}