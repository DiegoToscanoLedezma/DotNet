using Microsoft.AspNetCore.Mvc;

public class PokemonController : ControllerBase
{   
    private readonly IPokemonService _pokemonService;

    public PokemonController(IPokemonService pokemonService)
    {
        _pokemonService = pokemonService;
    }

    /// <summary>
    /// Obtener la data de un pokemon por su nombre.
    /// </summary>
    /// <param name="name">El nombre del pokemon a buscar, respetando las convenciones de pokeapi</param>
    /// <param name="other">Parametro extra de ejemplo lol</param>
    /// <returns>Datos del pokemon en cuestión.</returns>
    
    [HttpGet("BasicData")]
        public async Task<IActionResult> GetBasicData([FromQuery] string name, [FromQuery] string other)
    {
        var pokemon = await _pokemonService.GetPokemonAsync(name);

        return Ok(pokemon);
    }

    
}