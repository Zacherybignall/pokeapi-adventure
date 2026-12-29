using System;
using pokeapiadventure.Models;

namespace PokeapiAdventure.Services;

public interface IPokeApiClient
{
    Task<Pokemon?> GetPokemonByNameAsync(string name);
    Task<pokeapiadventure.Models.Type?> GetTypeByPokemonNameAsync(string url);
    Task PrintTypeByPokemonNameAsync(TypesOfPokemon[] types);
}
