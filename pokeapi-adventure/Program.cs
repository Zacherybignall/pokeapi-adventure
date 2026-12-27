using System.Net.Http.Json;

using var http = new HttpClient();
var pokemon = await http.GetFromJsonAsync<Pokemon>(
    "https://pokeapi.co/api/v2/pokemon/pikachu");

Console.WriteLine("Hello, World!");
Console.WriteLine($"{pokemon?.Name}, height: {pokemon?.Height}");
while (true) 
{
  Console.WriteLine("Enter pokemon name , then press enter");
  
  string pokemonname = Console.ReadLine();
  // let the user leave
  if ( pokemonname == "exit")
    {
       break;
    }
  // to be made into class/functions to call
  var pokemonapi = await http.GetFromJsonAsync<Pokemon>(
    "https://pokeapi.co/api/v2/pokemon/"+pokemonname);
  // Will need to handle N (but do not think it will be more then 2)
  var pokemontype = await http.GetFromJsonAsync<Type>(
    pokemonapi.Types[0].Type.Url);
    // will need to be a look for each , make a function on the class to list
    Console.WriteLine(pokemontype.Name);
    Console.WriteLine(pokemontype.Damage_relations.double_damage_from[0].Name);
}
// to be broken out into own class files 
public class Pokemon
{
    public string? Name { get; set; }
    public int Height { get; set; }
    public Types_of_Pokemon[] Types { get; set; }
}
public class Types_of_Pokemon
{
     public int Slot { get; set; }
     public NamedApiResource Type { get; set; }
}
public class Type
{
     public string Name { get; set; }
     public damage_relations Damage_relations { get; set; }
}

public class NamedApiResource
{
     public string? Name { get; set; }
     public string? Url { get; set; }
}
public class damage_relations
{
     public NamedApiResource[]? no_damage_to { get; set; }
     public NamedApiResource[]? half_damage_to { get; set; }
     public NamedApiResource[]? double_damage_to { get; set; }
     public NamedApiResource[]? no_damage_from { get; set; }
     public NamedApiResource[]? half_damage_from { get; set; }
     public NamedApiResource[]? double_damage_from { get; set; }
}

