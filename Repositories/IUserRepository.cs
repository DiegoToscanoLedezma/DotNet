public interface IUserRepository
{
    public Task<Object> GetUserById(int userId);

}

public class UserRepository: IUserRepository
{
    
    public async Task<Object> GetUserById(int userId)
    {
        var result = new { name = "Alex"};
        return result;
    }
}
