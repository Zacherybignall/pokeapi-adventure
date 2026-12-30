namespace pokeapiadventure.Models;

using System.Text.Json.Serialization;

public class DamageRelations
{
    //TODO: update all another classes
    [JsonPropertyName("no_damage_to")]
    public required NamedApiResource[] NoDamageTo { get; set; }

    [JsonPropertyName("half_damage_to")]
    public required NamedApiResource[] HalfDamageTo { get; set; }

    [JsonPropertyName("double_damage_to")]
    public required NamedApiResource[] DoubleDamageTo { get; set; }

    [JsonPropertyName("no_damage_from")]
    public required NamedApiResource[] NoDamageFrom { get; set; }

    [JsonPropertyName("half_damage_from")]
    public required NamedApiResource[] HalfDamageFrom { get; set; }

    [JsonPropertyName("double_damage_from")]
    public required NamedApiResource[] DoubleDamageFrom { get; set; }
    public void PrintDamageRelations()
    {
        Console.WriteLine("Strong against (Strengths)");
        PrintSection("Double damage to", DoubleDamageTo);
        PrintSection("No damage from", NoDamageFrom);
        PrintSection("Half damage from", HalfDamageFrom);

        Console.WriteLine();
        Console.WriteLine("Weak against (Weaknesses)");
        PrintSection("No damage to", NoDamageTo);
        PrintSection("Half damage to", HalfDamageTo);
        PrintSection("Double damage from", DoubleDamageFrom);

        Console.WriteLine();
        Console.WriteLine("All other types not listed will do normal damage both directions");

        Console.WriteLine(".·´¯`·.¸.·´¯`·.¸.·´¯`·.¸.·´¯`·.¸.·´¯`·.¸.·´¯`·.¸.·´¯`·.¸");
    }

    private static void PrintSection(string title, NamedApiResource[] types)
    {
        if (types.Length == 0)
        {
            Console.WriteLine($"{title}: Nothing");
        }
        else
        {
            // for all items withnin types add to a list and add a ',' if nothing empty string
            Console.WriteLine($"{title}: {string.Join(", ", types?.Select(t => t.Name) ?? Enumerable.Empty<string>())}");
        }
    }

}
