using System.Net.Http.Json;
using pokeapiadventure.Models;
public class PokeApiClient
{
    private readonly HttpClient _http;

    public PokeApiClient(HttpClient http)
    {
        _http = http;
    }
    // they all need to be tasks b/c of the Async call
    public Task<Pokemon?> GetPokemonByNameAsync(string name)
    {
        return _http.GetFromJsonAsync<Pokemon>($"pokemon/{name.ToLower()}");
    }
    public Task<pokeapiadventure.Models.Type?> GetTypeByPokemonNameAsync(string url)
    { 
        return _http.GetFromJsonAsync<pokeapiadventure.Models.Type>(url);
    }
}