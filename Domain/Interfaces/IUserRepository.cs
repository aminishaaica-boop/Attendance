using Attendance.Domain.Entities;

namespace Attendance.Domain.Interfaces;

public interface IUserRepository
{
    List<User> GetAll();
    User GetById(int id);
    User GetByUserName(string userName);
    bool AnyUsers();
    bool UserNameExists(string userName);
    bool EmailExists(string email);
    bool HasAttendance(int userId);
    void Add(User user);
    void Update(User user);
    void Delete(User user);
}