using Attendance.Domain.Entities;
using Attendance.Domain.Interfaces;
using Attendance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Attendance.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext dbcontext;

    public UserRepository(AppDbContext db)
    {
        dbcontext = db;
    }

    public List<User> GetAll()
    {
        return dbcontext.Users
            .Include(u => u.Role)
            .Include(u => u.UserDetails)
            .ToList();
    }

    public User GetById(int id)
    {
        return dbcontext.Users
            .Include(u => u.Role)
            .Include(u => u.UserDetails)
            .FirstOrDefault(u => u.Id == id);
    }

    public User GetByUserName(string userName)
    {
        return dbcontext.Users
            .Include(u => u.Role)
            .Include(u => u.UserDetails)
            .FirstOrDefault(u => u.UserName == userName);
    }

    public bool AnyUsers()
    {
        return dbcontext.Users.Any();
    }

    public bool UserNameExists(string userName)
    {
        return dbcontext.Users.Any(u => u.UserName == userName);
    }

    public bool EmailExists(string email)
    {
        return dbcontext.Users.Any(u => u.Email == email);
    }

    public bool HasAttendance(int userId)
    {
        return dbcontext.AttendanceRecords.Any(a => a.UserId == userId);
    }

    public void Add(User user)
    {
        dbcontext.Users.Add(user);
        dbcontext.SaveChanges();
    }

    public void Update(User user)
    {
        dbcontext.SaveChanges();
    }

    public void Delete(User user)
    {
        dbcontext.Users.Remove(user);
        dbcontext.SaveChanges();
    }
}