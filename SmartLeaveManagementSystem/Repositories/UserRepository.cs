using Microsoft.EntityFrameworkCore;
using SmartLeaveManagementSystem.Data;
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public IEnumerable<User> GetAll()
    {
        return _context.Users.Include(u => u.Role).ToList();
    }

    public User GetById(int id)
    {
        return _context.Users.Include(u => u.Role)
                             .FirstOrDefault(u => u.Id == id);
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
    }



    public void Update(User user)
    {
        _context.Users.Update(user);
    }

    public void Delete(int id)
    {
        var user = _context.Users.Find(id);
        if (user != null)
            _context.Users.Remove(user);
    }

    public bool Exists(int id)
    {
        return _context.Users.Any(e => e.Id == id);
    }

    public IEnumerable<Role> GetRoles()
    {
        return _context.Roles.ToList();
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}