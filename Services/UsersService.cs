public interface IUserService
{
    public Task<Object> GetUserById(int userId);
}

public class UserService: IUserService
{
    public IUserRepository _userRepository;

    public UserService(IUserRepository userRepository){
        _userRepository = userRepository;
    }
    
    public Task<Object> GetUserById(int userId)
    {
        return _userRepository.GetUserById(userId);
    }
}