using SmartLeaveManagementSystem.Models;

public interface IUserService
{
    IEnumerable<User> GetUsers();
    User GetUserById(int id);
    void CreateUser(User user);
    void UpdateUser(User user);
    void DeleteUser(int id);
    bool UserExists(int id);
    IEnumerable<Role> GetRoles();
}