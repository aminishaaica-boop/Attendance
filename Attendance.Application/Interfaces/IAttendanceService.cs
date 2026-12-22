using Attendance.Application.DTOs;

namespace Attendance.Application.Interfaces;

public interface IAttendanceService
{
    List<AttendanceDto> GetAll(int currentUserId, string role);
    void Add(SaveAttendanceDto dto, string recordedBy);
    void Update(int id, SaveAttendanceDto dto, string recordedBy, string role);
    void Delete(int id);
}