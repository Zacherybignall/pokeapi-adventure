# pokeapi-adventure

A command-line tool that takes a Pokémon’s name and shows its type matchups: what its type is strong against, what it is weak against, and which matchups deal normal damage.

## How It Works

1. The program prompts you to enter a Pokémon’s name.
2. It calls the PokéAPI to retrieve the Pokémon’s name and types.
3. For each type, it fetches the type’s `damage_relations`.
4. It displays:
   - **Strong against:** types it deals double damage to, half damage to, or no damage to.
   - **Weak against:** types that deal double, half, or no damage to it.
   - **Normal damage:** all types not listed in the special matchups deal normal damage in both directions.

## Example

```text
Enter a pokemon name , then press enter
pikachu

The following is the info for: pikachu
Type 1 of Pokemon: electric
Strong against (Strengths)
Double damage to: flying, water
No damage from: Nothing
Half damage from: flying, steel, electric

Weak against (Weaknesses)
No damage to: ground
Half damage to: grass, electric, dragon
Double damage from: ground


All other types not listed will do normal damage both directions
```

## Usage

Run the console app from the repository root:
```dotnet run --project pokeapi-adventure```

Run the console app from the `pokeapi-adventure` folder:

```cd pokeapi-adventure && dotnet run```

Run the unit tests from the repository root:
```dotnet test```

Note: A unit test is expected to fail. This is intentional: it demonstrates that a method is missing some of the fail-safes it needs.

## Version and tools
To build and test this app used dotnet version 
> 10.0.405

### Main adventure

| Top-level package | Requested | Resolved |
|---|---:|---:|
| Microsoft.Extensions.DependencyInjection | 11.0.1 | 11.0.1 |
| Microsoft.Extensions.Http | 11.0.1 | 11.0.1 |

### Testing adventure

| Top-level package | Requested | Resolved |
|---|---:|---:|
| coverlet.collector | 6.0.4 | 6.0.4 |
| Microsoft.Extensions.DependencyInjection | 11.0.1 | 11.0.1 |
| Microsoft.Extensions.Http | 11.0.1 | 11.0.1 |
| Microsoft.NET.Test.Sdk | 17.14.1 | 17.14.1 |
| NSubstitute | 6.2.0 | 6.2.0 |
| RichardSzalay.MockHttp | 7.1.0 | 7.1.0 |
| xunit | 2.9.3 | 2.9.3 |
| xunit.runner.visualstudio | 3.1.4 | 3.1.4 |