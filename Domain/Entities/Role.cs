namespace Attendance.Domain.Entities;
public class Role
{
    public int RoleId { get; set; }
    public string RoleName { get; set; }
    public string Description { get; set; }
    public List<User> Users { get; set; } 
}