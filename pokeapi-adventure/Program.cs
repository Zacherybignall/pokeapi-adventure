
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

                    var pokemonapi = await client.GetPokemonByNameAsync(pokemonname);
                    Console.WriteLine("The folowing is the info for: "+pokemonname );
                    await client.PrintTypeByPokemonNameAsync(pokemonapi.Types);
               }
          }
     }
}
