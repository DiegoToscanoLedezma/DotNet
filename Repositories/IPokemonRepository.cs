public interface IPokemonRepository
{
    Task<string> GetPokemonBasicData(string name);
}

public class PokemonRepository : IPokemonRepository
{
    private readonly HttpClient _httpClient;

    public PokemonRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> GetPokemonBasicData(string name)
    {
        HttpResponseMessage response = await _httpClient.GetAsync("https://pokeapi.co/api/v2/pokemon/" + name);
        return await response.Content.ReadAsStringAsync();
    }

}