
using System;
using pokeapiadventure.Models;
namespace pokeapiadventure
{
     class Program
     {
          static async Task Main(string[] args)
          {
                var DEBUG = true;
               
               //TODO: add dependency injection for these two 
               var http = new HttpClient { BaseAddress = new Uri("https://pokeapi.co/api/v2/") };
               var client = new PokeApiClient(http);

               // have this in place to check if the API is working
               if (DEBUG)
               {

                    var pokemon = await client.GetPokemonByNameAsync("pikachu");
                    Console.WriteLine($"{pokemon?.Name}, height: {pokemon?.Height}");
               }
               while (true)
               {
                    Console.WriteLine("Enter pokemon name , then press enter");

                    string pokemonname = Console.ReadLine();
                    // let the user leave
                    if (pokemonname == "exit")
                    {
                         break;
                    }
                    // to be made into class/functions to call
                    var pokemonapi = await client.GetPokemonByNameAsync(pokemonname);

                    // will need to be a look for each , make a function on the class to list
                    foreach (Types_of_Pokemon Types_of_Pokemon in pokemonapi.Types)
                    {

                         // Will need to handle N (but do not think it will be more then 2)
                         var pokemontype = await client.GetTypeByPokemonNameAsync(Types_of_Pokemon.Type.Url);
                         Console.WriteLine("Types_of_Pokemon.Type.Name " + Types_of_Pokemon.Type.Name);
                         Console.WriteLine("pokemontype.Name " + pokemontype.Name);
                         Console.WriteLine("pokemontype.Damage_relations for ");
                         pokemontype.Damage_relations.Print();
                         Console.WriteLine("\n");
                    }
               }
          }
     }
}
