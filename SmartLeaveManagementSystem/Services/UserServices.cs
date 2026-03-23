public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<User> GetUsers()
    {
        return _repository.GetAll();
    }

    public User GetUserById(int id)
    {
        return _repository.GetById(id);
    }

    public void CreateUser(User user)
    {
        _repository.Add(user);
        _repository.Save();
    }

    public void UpdateUser(User user)
    {
        _repository.Update(user);
        _repository.Save();
    }

    public void DeleteUser(int id)
    {
        _repository.Delete(id);
        _repository.Save();
    }

    public bool UserExists(int id)
    {
        return _repository.Exists(id);
    }

    public IEnumerable<Role> GetRoles()
    {
        return _repository.GetRoles();
    }
}