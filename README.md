# pokeapi-adventure
A command-line tool that takes a Pokémon's name and shows its strengths and weaknesses against other types.

## How It Works

1. The program prints a prompt and waits for the user to type a Pokémon's name.
2. It calls the PokéAPI with the name and retrieves the Pokémon's name and types.
3. For each type, it fetches `damage_relations` to get that type's matchups.
4. It combines the results and returns:
   - **Offense and defense:** the multipliers for attacking and defending against each type, shown as [describe format, e.g., 0x, 0.5x, 2x, 4x].
   - **Other types:** all remaining types with no special advantage or disadvantage.

## Usage

To run the console app from root
```dotnet run --project pokeapi-adventure

TO run Unit test from root 
```dotnet test