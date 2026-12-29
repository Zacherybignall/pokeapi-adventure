
using Microsoft.Extensions.DependencyInjection;
using PokeapiAdventure.Services;

namespace pokeapiadventure
{
     class Program
     {
          static async Task Main(string[] args)
          {
               var DEBUG = false;

               var services = new ServiceCollection();

               // adds the client as a service , handles the resouse clean up on its own.
               services.AddHttpClient<IPokeApiClient, PokeApiClient>();
               // service is create4d and then builds a PokeApiClient and its HttpClient
               using var provider = services.BuildServiceProvider();
               var client = provider.GetRequiredService<IPokeApiClient>();

               // have this in place to check if the API is working
               if (DEBUG)
               {
                    var pokemon = await client.GetPokemonByNameAsync("pikachu");
                    Console.WriteLine($"{pokemon?.Name}, height: {pokemon?.Height}");
               }
               while (true)
               {
                    Console.WriteLine("Enter a pokemon name , then press enter");

                    string? pokemonname = Console.ReadLine();
                    // let the user leave
                    if (pokemonname == "exit")
                    {
                         break;
                    }
                    else if (string.IsNullOrWhiteSpace(pokemonname))
                    {
                         Console.WriteLine("Please type at lease one char to search");
                         continue;
                    }

                    var pokemonapi = await client.GetPokemonByNameAsync(pokemonname);
                    if (pokemonapi != null)
                    {

                         Console.WriteLine();
                         Console.WriteLine("The following is the info for: " + pokemonname);
                         await client.PrintTypeByPokemonNameAsync(pokemonapi.Types);
                    }
               }
          }
     }
}
