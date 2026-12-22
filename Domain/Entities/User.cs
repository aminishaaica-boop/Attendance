namespace Attendance.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string PasswordHash { get; set; }
    public string Email { get; set; }
    public int RoleId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Role Role { get; set; }
    public UserDetails UserDetails { get; set; }
    public List<AttendanceRecord> AttendanceRecords { get; set; }
}