namespace pokeapiadventure.Models;
public class Pokemon
{
    public string? Name { get; set; }
    public int Height { get; set; }
    public Types_of_Pokemon[] Types { get; set; }
}