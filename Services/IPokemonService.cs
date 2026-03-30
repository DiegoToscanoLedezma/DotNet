using System.Text.Json;

public interface IPokemonService
{
    Task<Object> GetPokemonAsync(string name);
}

public class PokemonService : IPokemonService
{
    private readonly IPokemonRepository _pokemonRepository;

    public PokemonService(IPokemonRepository pokemonRepository)
    {
        _pokemonRepository = pokemonRepository;
    }

    public async Task<Object> GetPokemonAsync(string name)
    {
        try
        {
            string result = await _pokemonRepository.GetPokemonBasicData(name);
            var response = JsonSerializer.Deserialize<object>(result);
            return response;
        }
        catch (Exception ex)
        {
            return new { message = "¡Pokemon no encontrado!" };
        }


    }
}
