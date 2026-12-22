using Attendance.Domain.Entities;
using Attendance.Domain.Interfaces;
using Attendance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Attendance.Infrastructure.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly AppDbContext dbcontext;

    public AttendanceRepository(AppDbContext db)
    {
        dbcontext = db;
    }

    public List<AttendanceRecord> GetAll()
    {
        return dbcontext.AttendanceRecords
            .Include(a => a.User).ThenInclude(u => u.UserDetails)
            .Include(a => a.User).ThenInclude(u => u.Role)
            .ToList();
    }

    public AttendanceRecord GetById(int id)
    {
        return dbcontext.AttendanceRecords
            .Include(a => a.User).ThenInclude(u => u.UserDetails)
            .Include(a => a.User).ThenInclude(u => u.Role)
            .FirstOrDefault(a => a.AttendanceId == id);
    }

    public bool Exists(int userId, DateTime date, string course)
    {
        return dbcontext.AttendanceRecords.Any(a => a.UserId == userId && a.Date == date && a.Course == course);
    }

    public void Add(AttendanceRecord attendance)
    {
        dbcontext.AttendanceRecords.Add(attendance);
        dbcontext.SaveChanges();
    }

    public void Update(AttendanceRecord attendance)
    {
        dbcontext.SaveChanges();
    }

    public void Delete(AttendanceRecord attendance)
    {
        dbcontext.AttendanceRecords.Remove(attendance);
        dbcontext.SaveChanges();
    }
}