using System.Net;
using System.Net.Http.Json;
using pokeapiadventure.Models;
public class PokeApiClient
{
    private readonly HttpClient _http;

    public PokeApiClient(HttpClient http)
    {
        _http = http;
    }
    //TODO: error handling
    //they all need to be tasks b/c of the Async call
    public async Task<Pokemon?> GetPokemonByNameAsync(string name)
    {
        try
        {
            return await _http.GetFromJsonAsync<Pokemon>($"pokemon/{name.ToLower()}");

        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Could not read the data of '{name}'");
            if (ex.StatusCode == HttpStatusCode.NotFound)
            {
                Console.WriteLine($"Please check spelling");
            }
            else if (ex.StatusCode == HttpStatusCode.Forbidden)
            {
                Console.WriteLine($"Please remove any forbidden charters ");
            }
            return null;
        }
    }
    public Task<pokeapiadventure.Models.Type?> GetTypeByPokemonNameAsync(string url)
    {
        // can cheat here , since this will only run after GetPokemonByNameAsync , no need to check url
        // TODO: Show in unit test how this fails for future items since it can not catch HttpRequestExceptions
        return _http.GetFromJsonAsync<pokeapiadventure.Models.Type>(url);
    }
    public async Task PrintTypeByPokemonNameAsync(TypesOfPokemon[] types)
    {
        int index = 1;
        foreach (TypesOfPokemon Types_of_Pokemon in types)
        {

            // Will need to handle N (but do not think it will be more then 2)
            var pokemontype = await GetTypeByPokemonNameAsync(Types_of_Pokemon.Type.Url);
            // this is not head at this point , but wanted to remove the warning and does not hurt
            if (pokemontype?.DamageRelations is null)
            {
                Console.WriteLine("Something went wrong , please try a differet name");
                continue;
            }
            Console.WriteLine($"Type {index} of Pokemon: " + Types_of_Pokemon.Type.Name);
            pokemontype.DamageRelations.PrintDamageRelations();
            Console.WriteLine();
            index++;
        }
    }
}