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
    public async Task PrintTypeByPokemonNameAsync(Types_of_Pokemon[] types)
    {
        // TODO: need to set up this layout better so it  shows  strengths and weaknesses against other types rather then just a list
        int index = 1;
        // will need to be a look for each , make a function on the class to list
        foreach (Types_of_Pokemon Types_of_Pokemon in types)
        {

            // Will need to handle N (but do not think it will be more then 2)
            var pokemontype = await GetTypeByPokemonNameAsync(Types_of_Pokemon.Type.Url);
            Console.WriteLine($"Type {index} of Pokemon: " + Types_of_Pokemon.Type.Name);
            pokemontype.Damage_relations.Print();
            Console.WriteLine();
            index++;
        }
    }
}