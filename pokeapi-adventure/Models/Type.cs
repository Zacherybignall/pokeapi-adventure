namespace pokeapiadventure.Models;
using System.Text.Json.Serialization;

public class Type
{
     [JsonPropertyName("Name")]
     public required string Name { get; set; }
     
     [JsonPropertyName("Damage_relations")]
     public required DamageRelations DamageRelations { get; set; }
}
