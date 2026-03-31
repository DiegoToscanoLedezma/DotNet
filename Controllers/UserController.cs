using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    public IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Obtiene un usuario por su Id
    /// </summary>
    /// <param name="userId">El id del usuario a obtener</param>
    /// <returns>Datos del usuario.</returns>
    [HttpGet("UserById")]
    public async Task<Object> GetUsersById([FromHeader] int userId)
    {
        var user = await _userService.GetUserById(userId);
        return Ok(user);
    }

}