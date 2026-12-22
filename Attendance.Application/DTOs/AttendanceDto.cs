namespace Attendance.Application.DTOs;

public class AttendanceDto
{
    public int AttendanceId { get; set; }
    public int UserId { get; set; }
    public string StudentName { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; }
    public string Course { get; set; }
    public string RecordedBy { get; set; }
}