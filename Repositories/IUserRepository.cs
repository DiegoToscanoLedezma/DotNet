using backend.Models;

public interface IUserRepository
{
    public Task<Object> GetUserById(int userId);

}

public class UserRepository : IUserRepository
{

    private readonly EjemplosContext _context;

    public UserRepository(EjemplosContext context)
    {
        _context = context;
    }
    public async Task<Object> GetUserById(int userId)
    {
        var result = new Dictionary<string, string>();

        foreach (var usuario in _context.Usuarios.ToList())
        {
            result.Add(usuario.Nombre, usuario.Apellidos);
        }


        return result;
    }
}
