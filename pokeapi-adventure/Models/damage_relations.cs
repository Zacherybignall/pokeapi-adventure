namespace pokeapiadventure.Models;
using System.Text.Json.Serialization;

public class damage_relations
{
    //TODO: update all another classes
    [JsonPropertyName("no_damage_to")]
    public NamedApiResource[]? NoDamageTo { get; set; }

    [JsonPropertyName("half_damage_to")]
    public NamedApiResource[]? HalfDamageTo { get; set; }

    [JsonPropertyName("double_damage_to")]
    public NamedApiResource[]? DoubleDamageTo { get; set; }

    [JsonPropertyName("no_damage_from")]
    public NamedApiResource[]? NoDamageFrom { get; set; }

    [JsonPropertyName("half_damage_from")]
    public NamedApiResource[]? HalfDamageFrom { get; set; }

    [JsonPropertyName("double_damage_from")]
    public NamedApiResource[]? DoubleDamageFrom { get; set; }
    public void Print()
    {
        PrintSection("Double damage to", DoubleDamageTo);
        PrintSection("Half damage to", HalfDamageTo);
        PrintSection("No damage to", NoDamageTo);
        PrintSection("Double damage from", DoubleDamageFrom);
        PrintSection("Half damage from", HalfDamageFrom);
        PrintSection("No damage from", NoDamageFrom);
    }

    private static void PrintSection(string title, NamedApiResource[]? types)
    {
        // for all items withnin types add to a list and add a ',' if nothing empty string
        Console.WriteLine($"{title}: {string.Join(", ", types?.Select(t => t.Name) ?? Enumerable.Empty<string>())}");
    }

}
