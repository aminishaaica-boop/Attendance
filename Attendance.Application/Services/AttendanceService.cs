using Attendance.Application.DTOs;
using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
using Attendance.Domain.Interfaces;
using AutoMapper;

namespace Attendance.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository attendance;
    private readonly IUserRepository users;
    private readonly IMapper mapper;

    public AttendanceService(IAttendanceRepository attendance, IUserRepository users, IMapper mapper)
    {
        this.attendance = attendance;
        this.users = users;
        this.mapper = mapper;
    }

    // Admin sees all. Faculty sees students only. Student sees only their own.
    public List<AttendanceDto> GetAll(int currentUserId, string role)
    {
        var list = attendance.GetAll();

        if (role == "Student")
            list = list.Where(a => a.UserId == currentUserId).ToList();
        else if (role == "Faculty")
            list = list.Where(a => a.User.Role.RoleName == "Student").ToList();

        list = list.OrderByDescending(a => a.Date).ToList();
        return mapper.Map<List<AttendanceDto>>(list);
    }

    public void Add(SaveAttendanceDto dto, string recordedBy)
    {
        var student = users.GetById(dto.UserId);
        if (student == null || student.Role.RoleName != "Student")
            throw new Exception("Attendance can only be recorded for a student");

        if (attendance.Exists(dto.UserId, dto.Date, dto.Course))
            throw new Exception("Attendance is already recorded for this student, date and course");

        var record = mapper.Map<AttendanceRecord>(dto);
        record.RecordedBy = recordedBy;

        attendance.Add(record);
    }

    public void Update(int id, SaveAttendanceDto dto, string recordedBy, string role)
    {
        var record = attendance.GetById(id);
        if (record == null)
            throw new Exception("Attendance not found");

        if (role == "Faculty" && record.User.Role.RoleName != "Student")
            throw new Exception("You do not have permission");

        record.Date = dto.Date;
        record.Status = dto.Status;
        record.Course = dto.Course;
        record.RecordedBy = recordedBy;

        attendance.Update(record);
    }

    public void Delete(int id)
    {
        var record = attendance.GetById(id);
        if (record == null)
            throw new Exception("Attendance not found");

        attendance.Delete(record);
    }
}