using Attendance.Domain.Entities;

namespace Attendance.Domain.Interfaces;

public interface IRoleRepository
{
    List<Role> GetAll();
    Role GetById(int id);
    Role GetByName(string name);
    bool Any();
    void Add(Role role);
}