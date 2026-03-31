using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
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
    /// <returns>Datos del pokemon en cuestión.</returns>
    
    [HttpGet("BasicData")]
        public async Task<IActionResult> GetBasicData([FromQuery] string name)
    {
        var pokemon = await _pokemonService.GetPokemonAsync(name);

        return Ok(pokemon);
    }

    
}