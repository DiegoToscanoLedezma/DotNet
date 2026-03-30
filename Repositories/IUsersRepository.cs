public interface IUsersRepository
{
    public Task<Object> GetUsersById(int userId);

}

public class UsersRepository: IUsersRepository
{
    
    public async Task<Object> GetUsersById(int userId)
    {
        var result = new { name = "Alex"};
        return result;
    }
}
