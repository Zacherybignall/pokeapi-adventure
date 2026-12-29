using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using PokeapiAdventure.Services;
using RichardSzalay.MockHttp;


namespace pokeapi_adventure.Tests;


public class PokeApiClientTests
{
    // if there was more of these would need its own file / folder
    const string type13json = """
    {
        "name": "electric",
        "damage_relations": {
            "no_damage_to": [
                {
                    "name": "ground",
                    "url": "https://pokeapi.co/api/v2/type/5/"
                }
            ],
            "half_damage_to": [
                {
                    "name": "grass",
                    "url": "https://pokeapi.co/api/v2/type/12/"
                },
                {
                    "name": "electric",
                    "url": "https://pokeapi.co/api/v2/type/13/"
                },
                {
                    "name": "dragon",
                    "url": "https://pokeapi.co/api/v2/type/16/"
                }
            ],
            "double_damage_to": [
                {
                    "name": "flying",
                    "url": "https://pokeapi.co/api/v2/type/3/"
                },
                {
                    "name": "water",
                    "url": "https://pokeapi.co/api/v2/type/11/"
                }
            ],
            "no_damage_from": [],
            "half_damage_from": [
                {
                    "name": "flying",
                    "url": "https://pokeapi.co/api/v2/type/3/"
                },
                {
                    "name": "steel",
                    "url": "https://pokeapi.co/api/v2/type/9/"
                },
                {
                    "name": "electric",
                    "url": "https://pokeapi.co/api/v2/type/13/"
                }
            ],
            "double_damage_from": [
                {
                    "name": "ground",
                    "url": "https://pokeapi.co/api/v2/type/5/"
                }
            ]
        }
    }
    """;

    // this sets the base URL for the test not for the PokeApiClient
    private const string BaseUrl = "https://pokeapi.co/api/v2/";

    //used RichardSzalay.MockHttp was the easiet to set up
    private static (IPokeApiClient client, MockHttpMessageHandler mockHttp) CreateClient()
    {
        var mockHttp = new MockHttpMessageHandler();
        var services = new ServiceCollection();
        // adds the client as a services
        services.AddHttpClient<IPokeApiClient, PokeApiClient>()
                .ConfigurePrimaryHttpMessageHandler(() => mockHttp);

        var client = services.BuildServiceProvider().GetRequiredService<IPokeApiClient>();
        return (client, mockHttp);
    }
    [Fact]
    public async Task GetPokemonByNameAsync_ReturnsPokemonName_WhenFound()
    {
        var (client, mockHttp) = CreateClient();
        // This is what we return within the Client mock
        mockHttp.When($"{BaseUrl}pokemon/pikachu")
                .Respond("application/json", "{\"name\":\"pikachu\",\"types\":[],\"height\":3}");

        var pokemon = await client.GetPokemonByNameAsync("pikachu");

        Assert.NotNull(pokemon);
        Assert.Equal("pikachu", pokemon!.Name);
    }
    [Fact]

    public async Task GetPokemonByNameAsync_ReturnsCheckSpelling_WhenNotFound_v1()
    {
        var (client, mockHttp) = CreateClient();
        // This is what we return within the Client mock
        mockHttp.When($"{BaseUrl}pokemon/missingno")
                .Respond(HttpStatusCode.NotFound);

        var pokemon = await client.GetPokemonByNameAsync("missingno");
        // the API jsut returns null , it is up what calls GetPokemonByNameAsync to change what it is doing
        Assert.Null(pokemon);
    }
    [Fact]
    public async Task GetPokemonByNameAsync_ReturnsCheckSpelling_WhenNotFound_v2()
    {
        var (client, mockHttp) = CreateClient();
        // This is what we return within the Client mock
        mockHttp.When($"{BaseUrl}pokemon/missingno")
                .Respond(HttpStatusCode.NotFound);

        // Or since this is a console app we can look at the console and check the output
        var output = new StringWriter();
        var originalOut = Console.Out;
        Console.SetOut(output);
        try
        {
            await client.GetPokemonByNameAsync("missingno");
        }
        // used in case the test fails
        finally
        {
            Console.SetOut(originalOut);
        }
        // Since this is just checking test can be drift
        Assert.Contains("Please check spelling", output.ToString());
    }
    [Fact]
    public async Task GetPokemonByNameAsync_ReturnsRemoveForbidden()
    {
        var (client, mockHttp) = CreateClient();
        // This is what we return within the Client mock
        mockHttp.When($"{BaseUrl}pokemon/missingno")
                .Respond(HttpStatusCode.Forbidden);
        var output = new StringWriter();
        var originalOut = Console.Out;
        Console.SetOut(output);
        try
        {
            await client.GetPokemonByNameAsync("missingno");
        }
        // used in case the test fails
        finally
        {
            Console.SetOut(originalOut);
        }
        // Since this is just checking test can be drift
        Assert.Contains("Please remove any forbidden charters", output.ToString());
    }
    [Fact]
    public async Task GetTypeByPokemonNameAsync_ReturnsPokemonType_WhenFound()
    {

        var (client, mockHttp) = CreateClient();
        // This is what we return within the Client mock
        mockHttp.When($"{BaseUrl}type/13/")
                .Respond("application/json", type13json);

        var type = await client.GetTypeByPokemonNameAsync("https://pokeapi.co/api/v2/type/13/");

        Assert.NotNull(type);
        Assert.Equivalent(JsonSerializer.Deserialize<pokeapiadventure.Models.Type>(type13json), type);
    }
    [Fact]
    public async Task GetTypeByPokemonNameAsync_ReturnsCheckID_WhenNotFound()
    {

        var (client, mockHttp) = CreateClient();
        // This is what we return within the Client mock
        mockHttp.When($"{BaseUrl}type/-1/")
                .Respond(HttpStatusCode.Forbidden);

        // This will faill , since the items get got back is a HttpStatusCode.Forbidden and not a Json
        // There is no catch within the methoid to check for that 
        var type = await client.GetTypeByPokemonNameAsync("https://pokeapi.co/api/v2/type/-1/");

        Assert.NotNull(type);
        Assert.Equal(JsonSerializer.Deserialize<pokeapiadventure.Models.Type>(type13json), type);
    }
}
