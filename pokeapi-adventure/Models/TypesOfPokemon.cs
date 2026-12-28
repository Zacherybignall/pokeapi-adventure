namespace pokeapiadventure.Models;
using System.Text.Json.Serialization;

public class TypesOfPokemon
{
     [JsonPropertyName("Slot")]
     public required int Slot { get; set; }
     
     [JsonPropertyName("Type")]
     public required NamedApiResource Type { get; set; }
}