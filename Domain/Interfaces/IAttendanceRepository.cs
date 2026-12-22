using Attendance.Domain.Entities;

namespace Attendance.Domain.Interfaces;

public interface IAttendanceRepository
{
    List<AttendanceRecord> GetAll();
    AttendanceRecord GetById(int id);
    bool Exists(int userId, DateTime date, string course);
    void Add(AttendanceRecord attendance);
    void Update(AttendanceRecord attendance);
    void Delete(AttendanceRecord attendance);
}