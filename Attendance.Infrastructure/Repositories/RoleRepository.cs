using Attendance.Domain.Entities;
using Attendance.Domain.Interfaces;
using Attendance.Infrastructure.Data;

namespace Attendance.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly AppDbContext dbcontext;

    public RoleRepository(AppDbContext db)
    {
        dbcontext = db;
    }

    public List<Role> GetAll()
    {
        return dbcontext.Roles.ToList();
    }

    public Role GetById(int id)
    {
        return dbcontext.Roles.FirstOrDefault(r => r.RoleId == id);
    }

    public Role GetByName(string name)
    {
        return dbcontext.Roles.FirstOrDefault(r => r.RoleName == name);
    }

    public bool Any()
    {
        return dbcontext.Roles.Any();
    }

    public void Add(Role role)
    {
        dbcontext.Roles.Add(role);
        dbcontext.SaveChanges();
    }
}