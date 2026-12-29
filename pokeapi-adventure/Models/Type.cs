namespace pokeapiadventure.Models;
using System.Text.Json.Serialization;

public class Type
{
     [JsonPropertyName("name")]
     public required string Name { get; set; }
     
     [JsonPropertyName("damage_relations")]
     public required DamageRelations DamageRelations { get; set; }
}
